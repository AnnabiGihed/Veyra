namespace Veyra.Web.Tests.Features.Authentication;

using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Web.Features.Authentication;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the whole Google sign-in of the real host: the API challenge as nonce, admission of staff only, the
///               cookie and the sign-out.
/// </summary>
public sealed partial class SignInTests
{
	#region Constants
	/// <summary>
	/// The sign-in nonce the fake API issues, expected back in the request to Google.
	/// </summary>
	private const string Challenge = "api-issued-nonce-4f2a9c1d7b";

	/// <summary>
	/// The start of the Set-Cookie header of the staff session cookie.
	/// </summary>
	private const string AdminCookie = "__Host-veyra-admin=";
	#endregion

	#region Sign In Tests
	/// <summary>
	/// The nonce of the Google request is the challenge that the API issued.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_Started_UsesTheChallengeOfTheApiAsNonce()
	{
		using var host = CreateHost(isStaff: true);
		using var browser = host.CreateBrowser();

		using var response = await browser.GetAsync(new Uri("/signin", UriKind.Relative));

		Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
		var query = QueryHelpers.ParseQuery(response.Headers.Location?.Query);
		Assert.Equal(Challenge, query["nonce"]);
		Assert.Equal("S256", query["code_challenge_method"]);
	}

	/// <summary>
	/// Staff end with a protected cookie that holds no token, and pages read the API with the session of the server.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_OfStaff_IssuesASessionCookieWithoutTokens()
	{
		using var host = CreateHost(isStaff: true);
		using var browser = host.CreateBrowser();

		using var callback = await SignInAsync(host, browser);

		Assert.Equal("/", callback.Headers.Location?.OriginalString);
		var cookie = Assert.Single(callback.Headers.GetValues("Set-Cookie"), value => value.StartsWith(AdminCookie, StringComparison.Ordinal));
		Assert.Contains("; secure", cookie, StringComparison.OrdinalIgnoreCase);
		Assert.Contains("; httponly", cookie, StringComparison.OrdinalIgnoreCase);
		Assert.Contains("; samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain("expires=", cookie, StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain("staff-access", cookie, StringComparison.Ordinal);
		var exchange = Assert.Single(host.Api.Calls, call => string.Equals(call.Path, "api/v1/sessions", StringComparison.Ordinal));
		Assert.Contains(host.Google.IdToken, exchange.Body, StringComparison.Ordinal);

		var page = await browser.GetStringAsync(new Uri("/", UriKind.Relative));

		Assert.Contains("Overview", page, StringComparison.Ordinal);
		Assert.DoesNotContain("staff-access", page, StringComparison.Ordinal);
		Assert.DoesNotContain("staff-refresh", page, StringComparison.Ordinal);
		Assert.Contains(host.Api.Calls, call => call.Path.StartsWith("api/v1/admin/retail/stores", StringComparison.Ordinal)
			&& string.Equals(call.Bearer, "staff-access", StringComparison.Ordinal));
	}

	/// <summary>
	/// An account that the API does not treat as staff gets no cookie, and its session ends at once.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_OfSomeoneElse_IsRefusedAndTheSessionEnds()
	{
		using var host = CreateHost(isStaff: false);
		using var browser = host.CreateBrowser();

		using var callback = await SignInAsync(host, browser);

		Assert.Equal("/signin-failed", callback.Headers.Location?.OriginalString);
		Assert.DoesNotContain(
			callback.Headers.TryGetValues("Set-Cookie", out var cookies) ? cookies : [],
			value => value.StartsWith(AdminCookie, StringComparison.Ordinal));
		Assert.Contains(host.Api.Calls, call => string.Equals(call.Method, "DELETE", StringComparison.Ordinal)
			&& string.Equals(call.Path, "api/v1/sessions/current", StringComparison.Ordinal));
		using var page = await browser.GetAsync(new Uri("/", UriKind.Relative));
		Assert.Equal(HttpStatusCode.Redirect, page.StatusCode);
	}

	/// <summary>
	/// A sign-out without the antiforgery token of the page is refused; with it the API session and the cookie end.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignOut_EndsTheApiSessionAndTheCookie()
	{
		using var host = CreateHost(isStaff: true);
		using var browser = host.CreateBrowser();
		using var callback = await SignInAsync(host, browser);
		var page = await browser.GetStringAsync(new Uri("/", UriKind.Relative));
		var token = AntiforgeryToken().Match(page).Groups["token"].Value;
		using var empty = new FormUrlEncodedContent([]);
		using var forged = await browser.PostAsync(new Uri("/signout", UriKind.Relative), empty);
		Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);

		using var form = new FormUrlEncodedContent(new Dictionary<string, string>(StringComparer.Ordinal) { ["__RequestVerificationToken"] = token });
		using var response = await browser.PostAsync(new Uri("/signout", UriKind.Relative), form);

		Assert.Equal("/signed-out", response.Headers.Location?.OriginalString);
		Assert.Contains(host.Api.Calls, call => string.Equals(call.Method, "DELETE", StringComparison.Ordinal));
		using var after = await browser.GetAsync(new Uri("/", UriKind.Relative));
		Assert.Equal(HttpStatusCode.Redirect, after.StatusCode);
	}

	/// <summary>
	/// The open pages of a session that signs out learn that it was its owner who ended it.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignOut_TellsOpenPagesThatTheOwnerSignedOut()
	{
		using var host = CreateHost(isStaff: true);
		using var browser = host.CreateBrowser();
		using var callback = await SignInAsync(host, browser);
		var page = await browser.GetStringAsync(new Uri("/", UriKind.Relative));
		var ended = new List<bool>();
		host.Services.GetRequiredService<IStaffSessionStore>().Ended += (_, args) => ended.Add(args.IsSignOut);
		using var form = new FormUrlEncodedContent(new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["__RequestVerificationToken"] = AntiforgeryToken().Match(page).Groups["token"].Value,
		});

		using var response = await browser.PostAsync(new Uri("/signout", UriKind.Relative), form);

		Assert.True(Assert.Single(ended));
	}

	/// <summary>
	/// A callback that did not start at the host is refused with the page that says so.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Callback_WithoutCorrelation_IsRefused()
	{
		using var host = CreateHost(isStaff: true);
		using var browser = host.CreateBrowser();

		using var response = await browser.GetAsync(new Uri("/signin-pivot-google?code=x&state=forged", UriKind.Relative));

		Assert.Equal("/signin-failed", response.Headers.Location?.OriginalString);
	}
	#endregion

	#region Outage Tests
	/// <summary>
	/// Closing the tab during a sign-out does not keep the session: the API is still told, and the session is forgotten.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignOut_WhenTheBrowserLeaves_StillEndsBothSessions()
	{
		using var host = CreateHost(isStaff: true);
		using var api = new HeldSignOut(host.Api);
		host.ApiHandler = api;
		using var browser = host.CreateBrowser();
		using var callback = await SignInAsync(host, browser);
		var page = await browser.GetStringAsync(new Uri("/", UriKind.Relative));
		var ended = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		host.Services.GetRequiredService<IStaffSessionStore>().Ended += (_, _) => ended.TrySetResult();
		using var form = new FormUrlEncodedContent(new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["__RequestVerificationToken"] = AntiforgeryToken().Match(page).Groups["token"].Value,
		});
		using var tab = new CancellationTokenSource();

		var signOut = browser.PostAsync(new Uri("/signout", UriKind.Relative), form, tab.Token);
		await api.Reached.Task;
		await tab.CancelAsync();
		api.Release.SetResult();

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => signOut);
		Assert.False(await api.WasCancelled.Task);
		await ended.Task.WaitAsync(TimeSpan.FromSeconds(5));
	}

	/// <summary>
	/// A sign-out while the session cannot be renewed still asks the API to end it.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignOut_WhenRenewalFails_StillEndsTheApiSession()
	{
		using var host = CreateHost(isStaff: true);
		host.Api.Answer("POST api/v1/sessions", new SessionTokens("staff-access", DateTimeOffset.UtcNow.AddMinutes(-1), "staff-refresh"));
		host.Api.Answer("POST api/v1/sessions/refresh", new { title = "Unavailable" }, HttpStatusCode.ServiceUnavailable);
		using var browser = host.CreateBrowser();
		using var callback = await SignInAsync(host, browser);
		var page = await browser.GetStringAsync(new Uri("/", UriKind.Relative));
		using var form = new FormUrlEncodedContent(new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["__RequestVerificationToken"] = AntiforgeryToken().Match(page).Groups["token"].Value,
		});

		using var response = await browser.PostAsync(new Uri("/signout", UriKind.Relative), form);

		Assert.Equal("/signed-out", response.Headers.Location?.OriginalString);
		Assert.Contains(host.Api.Calls, call => string.Equals(call.Method, "DELETE", StringComparison.Ordinal)
			&& string.Equals(call.Bearer, "staff-access", StringComparison.Ordinal));
	}

	/// <summary>
	/// A page read while the session cannot be renewed says so at once: the answer made up for the missing token is not
	/// retried, and the calls of the page share the one failed attempt.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Page_WhenRenewalFails_SaysSoAndRefreshesOnce()
	{
		using var host = CreateHost(isStaff: true);
		host.Api.Answer("POST api/v1/sessions", new SessionTokens("staff-access", DateTimeOffset.UtcNow.AddMinutes(-1), "staff-refresh"));
		host.Api.Answer("POST api/v1/sessions/refresh", new { title = "Unavailable" }, HttpStatusCode.ServiceUnavailable);
		using var browser = host.CreateBrowser();
		using var callback = await SignInAsync(host, browser);

		var page = await browser.GetStringAsync(new Uri("/", UriKind.Relative));

		Assert.Contains("The sign-in could not be renewed just now.", page, StringComparison.Ordinal);
		Assert.Single(host.Api.Calls, call => string.Equals(call.Path, "api/v1/sessions/refresh", StringComparison.Ordinal));
	}
	#endregion

	#region Return Address Tests
	/// <summary>
	/// After a sign-in the browser only goes to a page of this host.
	/// </summary>
	/// <param name="returnUrl">The asked address, percent-encoded.</param>
	/// <param name="expected">The address after the sign-in.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("%2Fingredients", "/ingredients")]
	[InlineData("https%3A%2F%2Fevil.test", "/")]
	[InlineData("%2F%2Fevil.test", "/")]
	[InlineData("%2F%5Cevil.test", "/")]
	[InlineData("%2Fpath%5C..", "/")]
	[InlineData("%2F%09%2Fevil.test", "/")]
	[InlineData("%2F%0D%0ASet-Cookie%3Ax", "/")]
	[InlineData("%2F%00", "/")]
	[InlineData("%2F%7F", "/")]
	[InlineData("%2F%C2%85%2Fevil.test", "/")]
	[InlineData("javascript%3Aalert(1)", "/")]
	public async Task SignIn_ReturnsOnlyToAPageOfThisHost(string returnUrl, string expected)
	{
		using var host = CreateHost(isStaff: true);
		using var browser = host.CreateBrowser();

		using var callback = await SignInAsync(host, browser, $"/signin?returnUrl={returnUrl}");

		Assert.Equal(expected, callback.Headers.Location?.OriginalString);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Starts a published host whose API knows one challenge and one session.
	/// </summary>
	/// <param name="isStaff">Whether the API lets the session read the staff log.</param>
	/// <returns>The host.</returns>
	private static WebFactory CreateHost(bool isStaff)
	{
		var host = WebFactory.Production();
		host.Api.Answer("POST api/v1/sessions/challenges", new SignInChallenge(Challenge, DateTimeOffset.UtcNow.AddMinutes(5)));
		host.Api.Answer("POST api/v1/sessions", new SessionTokens("staff-access", DateTimeOffset.UtcNow.AddMinutes(10), "staff-refresh"));
		host.Api.Answer("GET api/v1/admin/audit", Samples.Page<AuditEntryView>(), isStaff ? HttpStatusCode.OK : HttpStatusCode.Forbidden);
		return host;
	}

	/// <summary>
	/// Signs in as a browser would, with Google played by the fake.
	/// </summary>
	/// <param name="host">The host.</param>
	/// <param name="browser">The browser.</param>
	/// <param name="signIn">The address that starts the sign-in.</param>
	/// <returns>The answer to the callback of Google.</returns>
	private static async Task<HttpResponseMessage> SignInAsync(WebFactory host, HttpClient browser, string signIn = "/signin")
	{
		using var start = await browser.GetAsync(new Uri(signIn, UriKind.Relative)).ConfigureAwait(false);
		var query = QueryHelpers.ParseQuery(start.Headers.Location?.Query);
		host.Google.Nonce = query["nonce"].ToString();
		var answer = new Dictionary<string, string?>(StringComparer.Ordinal) { ["code"] = "authorization-code", ["state"] = query["state"].ToString() };
		if (string.Equals(query["response_mode"], "form_post", StringComparison.Ordinal))
		{
			using var form = new FormUrlEncodedContent(answer.Select(entry => KeyValuePair.Create(entry.Key, entry.Value ?? string.Empty)));
			return await browser.PostAsync(new Uri("/signin-pivot-google", UriKind.Relative), form).ConfigureAwait(false);
		}

		return await browser.GetAsync(new Uri(QueryHelpers.AddQueryString("/signin-pivot-google", answer), UriKind.Relative)).ConfigureAwait(false);
	}

	/// <summary>
	/// Finds the antiforgery token in a page.
	/// </summary>
	/// <returns>The expression.</returns>
	[GeneratedRegex("name=\"__RequestVerificationToken\" value=\"(?<token>[^\"]+)\"", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
	private static partial Regex AntiforgeryToken();
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Holds the call that ends an API session until the test releases it, and notes whether the host gave up
	///               on it meanwhile.
	/// </summary>
	/// <param name="api">The fake that answers.</param>
	private sealed class HeldSignOut(HttpMessageHandler api) : DelegatingHandler(api)
	{
		#region Properties
		/// <summary>
		/// Gets the signal that the call arrived.
		/// </summary>
		public TaskCompletionSource Reached { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

		/// <summary>
		/// Gets the signal that lets the call go on.
		/// </summary>
		public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

		/// <summary>
		/// Gets whether the host had cancelled the call when it was released.
		/// </summary>
		public TaskCompletionSource<bool> WasCancelled { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
		#endregion

		#region Overrides
		/// <inheritdoc />
		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request.Method == HttpMethod.Delete)
			{
				Reached.TrySetResult();
				await Release.Task.ConfigureAwait(false);
				WasCancelled.TrySetResult(cancellationToken.IsCancellationRequested);
			}

			return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
		}
		#endregion
	}
	#endregion
}
