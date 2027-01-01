namespace Veyra.Web.Tests.Features.Authentication;

using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Veyra.Web.Features.Authentication;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the renewal of the API session that the server holds for a signed-in staff member.
/// </summary>
public sealed class StaffTokenTests : IDisposable
{
	#region Constants
	/// <summary>
	/// The API call that renews a session.
	/// </summary>
	private const string Refresh = "POST api/v1/sessions/refresh";

	/// <summary>
	/// How many calls ask for the token at the same time.
	/// </summary>
	private const int ParallelCalls = 20;
	#endregion

	#region Fields
	/// <summary>
	/// The api.
	/// </summary>
	private readonly FakeApi api = new();
	/// <summary>
	/// The clock.
	/// </summary>
	private readonly FakeTimeProvider clock = new(Samples.Moment);
	/// <summary>
	/// The sessions.
	/// </summary>
	private readonly StaffSessionStore sessions;
	/// <summary>
	/// The tokens.
	/// </summary>
	private readonly StaffTokenService tokens;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="StaffTokenTests"/> class.
	/// </summary>
	public StaffTokenTests()
	{
		sessions = new StaffSessionStore(new EphemeralDataProtectionProvider(), clock);
		tokens = new StaffTokenService(sessions, new SessionClient(api, Configuration()), clock);
	}
	#endregion

	#region Renewal Tests
	/// <summary>
	/// Calls that arrive together after expiry renew the single-use refresh token once.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task GetAccessToken_ExpiredUnderParallelCalls_RefreshesOnce()
	{
		var gate = new TaskCompletionSource();
		api.Answer(Refresh, async _ =>
		{
			await gate.Task.ConfigureAwait(false);
			return FakeApi.Json(Tokens("second"));
		});
		var key = sessions.Add(Tokens("first"), clientAddress: null);
		clock.Advance(TimeSpan.FromMinutes(11));

		var calls = Enumerable.Range(0, ParallelCalls).Select(_ => tokens.GetAccessTokenAsync(key, CancellationToken.None)).ToArray();
		gate.SetResult();
		var results = await Task.WhenAll(calls);

		Assert.All(results, result => Assert.Equal("second-access", result.AccessToken));
		var call = Assert.Single(api.Calls);
		Assert.Contains("first-refresh", call.Body, StringComparison.Ordinal);
	}

	/// <summary>
	/// A refused access token is renewed once and the request is sent again with its body.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Send_AnsweredUnauthorized_RenewsAndRepeatsTheBody()
	{
		api.Answer(Refresh, Tokens("second"));
		api.Answer("POST api/v1/thing", call => Task.FromResult(new HttpResponseMessage(
			string.Equals(call.Bearer, "second-access", StringComparison.Ordinal) ? HttpStatusCode.OK : HttpStatusCode.Unauthorized)));
		var key = sessions.Add(Tokens("first"), clientAddress: null);

		using var response = await SendAsync(key);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		var sent = api.Calls.Where(call => string.Equals(call.Path, "api/v1/thing", StringComparison.Ordinal)).ToArray();
		Assert.Equal(2, sent.Length);
		Assert.All(sent, call => Assert.Equal("payload", call.Body));
	}

	/// <summary>
	/// A cancelled end still forgets the session: nobody can go on using it here.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task End_WhenCancelled_StillForgetsTheSession()
	{
		var key = sessions.Add(Tokens("first"), clientAddress: null);
		clock.Advance(TimeSpan.FromMinutes(11));
		using var cancelled = new CancellationTokenSource();
		await cancelled.CancelAsync();

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => tokens.EndAsync(key, cancelled.Token));

		Assert.Null(sessions.Find(key));
	}

	/// <summary>
	/// A request that names no session reaches no API.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Send_WithoutASession_IsUnauthorizedWithoutACall()
	{
		using var response = await SendAsync("unknown");

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
		Assert.Empty(api.Calls);
	}

	/// <summary>
	/// Calls that wait while a refresh fails get its outcome; none sends the same refresh token again.
	/// </summary>
	/// <param name="status">The answer to the refresh, or 0 when it is lost.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(429)]
	[InlineData(503)]
	[InlineData(0)]
	public async Task GetAccessToken_WhenRefreshFailsUnderParallelCalls_SharesTheOneAttempt(int status)
	{
		var gate = new TaskCompletionSource();
		api.Answer(Refresh, async _ =>
		{
			await gate.Task.ConfigureAwait(false);
			return status == 0 ? throw new HttpRequestException("lost") : new HttpResponseMessage((HttpStatusCode)status);
		});
		var key = sessions.Add(Tokens("first"), clientAddress: null);
		clock.Advance(TimeSpan.FromMinutes(11));

		var calls = Enumerable.Range(0, ParallelCalls).Select(_ => tokens.GetAccessTokenAsync(key, CancellationToken.None)).ToArray();
		gate.SetResult();
		var results = await Task.WhenAll(calls);

		Assert.All(results, result => Assert.Equal(AccessTokenLease.Unavailable, result));
		Assert.Single(api.Calls);
		Assert.NotNull(sessions.Find(key));
	}

	/// <summary>
	/// A failed attempt is kept only for a short time; later calls try again.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task GetAccessToken_AWhileAfterAFailedRefresh_TriesAgain()
	{
		api.Answer(Refresh, new { title = "Busy" }, HttpStatusCode.ServiceUnavailable);
		var key = sessions.Add(Tokens("first"), clientAddress: null);
		clock.Advance(TimeSpan.FromMinutes(11));
		await tokens.GetAccessTokenAsync(key, CancellationToken.None);
		api.Answer(Refresh, Tokens("second"));
		clock.Advance(TimeSpan.FromMinutes(1));

		var lease = await tokens.GetAccessTokenAsync(key, CancellationToken.None);

		Assert.Equal("second-access", lease.AccessToken);
		Assert.Equal(2, api.Calls.Count);
	}

	/// <summary>
	/// A concurrent change in the API is tried again at once.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task GetAccessToken_WhenRefreshConflictsOnce_TriesAgain()
	{
		var attempts = 0;
		api.Answer(Refresh, _ => Task.FromResult(++attempts == 1
			? new HttpResponseMessage(HttpStatusCode.Conflict)
			: FakeApi.Json(Tokens("second"))));
		var key = sessions.Add(Tokens("first"), clientAddress: null);
		clock.Advance(TimeSpan.FromMinutes(11));

		var lease = await tokens.GetAccessTokenAsync(key, CancellationToken.None);

		Assert.Equal("second-access", lease.AccessToken);
		Assert.Equal(2, attempts);
	}

	/// <summary>
	/// A conflict that stays means "could not renew now" after a few attempts, and keeps the sign-in.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task GetAccessToken_WhenRefreshKeepsConflicting_IsUnavailable()
	{
		api.Answer(Refresh, new { title = "Conflict" }, HttpStatusCode.Conflict);
		var key = sessions.Add(Tokens("first"), clientAddress: null);
		clock.Advance(TimeSpan.FromMinutes(11));

		var lease = await tokens.GetAccessTokenAsync(key, CancellationToken.None);

		Assert.Equal(AccessTokenLease.Unavailable, lease);
		Assert.Equal(3, api.Calls.Count);
		Assert.NotNull(sessions.Find(key));
	}

	/// <summary>
	/// A refused refresh ends the sign-in; a concurrent change, a limit or an unreachable API keeps it for a later try.
	/// </summary>
	/// <param name="status">The answer to the refresh.</param>
	/// <param name="isKept">Whether the session stays.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(HttpStatusCode.Unauthorized, false)]
	[InlineData(HttpStatusCode.Conflict, true)]
	[InlineData(HttpStatusCode.TooManyRequests, true)]
	[InlineData(HttpStatusCode.ServiceUnavailable, true)]
	public async Task GetAccessToken_WhenRefreshFails_KeepsOnlyAnUnspentSession(HttpStatusCode status, bool isKept)
	{
		api.Answer(Refresh, new { title = "Refused" }, status);
		var key = sessions.Add(Tokens("first"), clientAddress: null);
		clock.Advance(TimeSpan.FromMinutes(11));

		var token = await tokens.GetAccessTokenAsync(key, CancellationToken.None);

		Assert.Null(token.AccessToken);
		Assert.Equal(!isKept, token.IsEnded);
		Assert.Equal(isKept, sessions.Find(key) is not null);
		Assert.Equal(status == HttpStatusCode.Conflict ? 3 : 1, api.Calls.Count);
	}

	/// <summary>
	/// A session ends eight hours after the sign-in, however often it was renewed.
	/// </summary>
	[Fact]
	public void Find_AfterEightHours_FindsNothing()
	{
		var key = sessions.Add(Tokens("first"), clientAddress: null);

		clock.Advance(StaffSessionStore.Lifetime);

		Assert.Null(sessions.Find(key));
	}
	#endregion

	#region Outcome Tests
	/// <summary>
	/// A renewal that could not happen now is not the end of the sign-in: the answer says unavailable, not unauthorised.
	/// </summary>
	/// <param name="status">The answer to the refresh, or 0 when the API cannot be reached.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(429)]
	[InlineData(500)]
	[InlineData(503)]
	[InlineData(0)]
	public async Task Send_WhenRenewalIsImpossibleNow_IsUnavailableAndKeepsTheSession(int status)
	{
		api.Answer(Refresh, _ => status == 0
			? throw new HttpRequestException("unreachable")
			: Task.FromResult(new HttpResponseMessage((HttpStatusCode)status)));
		var key = sessions.Add(Tokens("first"), clientAddress: null);
		clock.Advance(TimeSpan.FromMinutes(11));

		await Assert.ThrowsAsync<SessionRenewalUnavailableException>(() => SendAsync(key));

		Assert.NotNull(sessions.Find(key));
	}

	/// <summary>
	/// A member who is no longer staff is signed out at the first refusal.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Send_AnsweredForbidden_EndsTheSession()
	{
		api.Answer("POST api/v1/thing", new { title = "Forbidden" }, HttpStatusCode.Forbidden);
		api.Answer("DELETE api/v1/sessions/current", new { }, HttpStatusCode.NoContent);
		var key = sessions.Add(Tokens("first"), clientAddress: null);

		using var response = await SendAsync(key);

		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
		Assert.Null(sessions.Find(key));
		Assert.Contains(api.Calls, call => string.Equals(call.Method, "DELETE", StringComparison.Ordinal));
	}

	/// <summary>
	/// An open page learns at once that its session ended, without waiting for the next check.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Revalidator_WhenTheSessionIsRemoved_ReportsAnonymousAtOnce()
	{
		var key = sessions.Add(Tokens("first"), clientAddress: null);
		using var states = new StaffSessionRevalidator(NullLoggerFactory.Instance, sessions);
		states.SetAuthenticationState(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity([new Claim(StaffClaims.SessionKey, key)], "test")))));

		sessions.Remove(key);

		var state = await states.GetAuthenticationStateAsync();
		Assert.False(state.User.Identity?.IsAuthenticated ?? false);
	}

	/// <summary>
	/// The renewal tells the API the address that signed in, with the proxy key that lets the API believe it.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Refresh_CarriesTheAddressOfTheSignIn()
	{
		api.Answer(Refresh, Tokens("second"));
		var key = sessions.Add(Tokens("first"), IPAddress.Parse("203.0.113.9"));
		clock.Advance(TimeSpan.FromMinutes(11));

		await tokens.GetAccessTokenAsync(key, CancellationToken.None);

		var call = Assert.Single(api.Calls);
		Assert.Equal("203.0.113.9", call.ForwardedFor);
		Assert.Equal(WebFactory.ProxyKey, call.ProxyKey);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => api.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the settings of the session calls.
	/// </summary>
	/// <returns>The settings.</returns>
	private static IConfiguration Configuration() => new ConfigurationBuilder()
		.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal) { ["ReverseProxy:Key"] = WebFactory.ProxyKey })
		.Build();

	/// <summary>
	/// Builds tokens whose access token lasts ten minutes from the start of the test.
	/// </summary>
	/// <param name="name">The start of both tokens.</param>
	/// <returns>The tokens.</returns>
	private static SessionTokens Tokens(string name) => new($"{name}-access", Samples.Moment.AddMinutes(name is "first" ? 10 : 30), $"{name}-refresh");

	/// <summary>
	/// Sends a body through the token handler.
	/// </summary>
	/// <param name="key">The session.</param>
	/// <returns>The answer.</returns>
	private async Task<HttpResponseMessage> SendAsync(string key)
	{
		using var handler = new StaffTokenHandler(tokens) { InnerHandler = api };
		using var invoker = new HttpMessageInvoker(handler, disposeHandler: false);
		using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.veyra.test/api/v1/thing") { Content = new StringContent("payload") };
		request.Options.Set(StaffTokenHandler.SessionOption, key);
		return await invoker.SendAsync(request, CancellationToken.None).ConfigureAwait(false);
	}
	#endregion
}
