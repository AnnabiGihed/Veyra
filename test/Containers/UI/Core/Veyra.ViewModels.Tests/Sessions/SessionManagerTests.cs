namespace Veyra.ViewModels.Tests.Sessions;

using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies sign-in, renewal, sign-out and account switching.
/// </summary>
public sealed class SessionManagerTests : IDisposable
{
	#region Fields
	/// <summary>
	/// The clock.
	/// </summary>
	private readonly FakeTimeProvider clock = new(new DateTimeOffset(2026, 12, 29, 8, 0, 0, TimeSpan.Zero));

	/// <summary>
	/// The file.
	/// </summary>
	private readonly MemoryFile file = new();

	/// <summary>
	/// The google.
	/// </summary>
	private readonly FakeGoogle google = new();

	/// <summary>
	/// The data.
	/// </summary>
	private readonly RecordingData data = new();

	/// <summary>
	/// The fake server.
	/// </summary>
	private readonly FakeTransport transport;

	/// <summary>
	/// The session manager under test.
	/// </summary>
	private readonly SessionManager sessions;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SessionManagerTests"/> class.
	/// </summary>
	public SessionManagerTests()
	{
		transport = new FakeTransport(clock);
		sessions = new SessionManager(transport, new ProtectedTokenStore(file), google, () => [data], clock);
	}
	#endregion

	#region Sign-in Tests
	/// <summary>
	/// Verifies that a sign-in stores the account and survives a restart.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignInAsync_Accepted_StoresSession()
	{
		Assert.Equal(SignInFailure.None, await sessions.SignInAsync(default));
		using var restarted = new SessionManager(transport, new ProtectedTokenStore(file), google, () => [data], clock);
		await restarted.RestoreAsync(default);
		Assert.Equal(SessionState.SignedIn, restarted.State);
		Assert.Equal(transport.AccountId, restarted.AccountId);
	}

	/// <summary>
	/// Verifies that a build without a client identifier says so instead of failing.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignInAsync_NotConfigured_Reports()
	{
		google.IsConfigured = false;
		Assert.Equal(SignInFailure.NotConfigured, await sessions.SignInAsync(default));
		Assert.Empty(transport.Calls);
	}

	/// <summary>
	/// Verifies that closing the picker signs nobody in.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignInAsync_Cancelled_StaysSignedOut()
	{
		google.Answer = new GoogleIdentity(null, SignInFailure.Cancelled);
		Assert.Equal(SignInFailure.Cancelled, await sessions.SignInAsync(default));
		Assert.Equal(SessionState.SignedOut, sessions.State);
	}
	#endregion

	#region Renewal Tests
	/// <summary>
	/// Verifies that concurrent callers renew an expired token once.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetAccessTokenAsync_Expired_RenewsOnce()
	{
		await sessions.SignInAsync(default);
		clock.Advance(TimeSpan.FromMinutes(20));
		var tokens = await Task.WhenAll(sessions.GetAccessTokenAsync(null, default), sessions.GetAccessTokenAsync(null, default));
		Assert.All(tokens, token => Assert.Equal("access-2", token.Value));
		Assert.Equal(1, transport.Calls.Count(call => call.StartsWith("POST sessions/refresh", StringComparison.Ordinal)));
	}

	/// <summary>
	/// Verifies that a lost connection keeps the person signed in.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetAccessTokenAsync_Offline_KeepsSession()
	{
		await sessions.SignInAsync(default);
		clock.Advance(TimeSpan.FromMinutes(20));
		transport.RefreshFailure = ApiError.Unreachable();
		var token = await sessions.GetAccessTokenAsync(null, default);
		Assert.True(token.Error?.IsUnreachable);
		Assert.Equal(SessionState.SignedIn, sessions.State);
	}

	/// <summary>
	/// Verifies that a refused renewal ends the session and keeps the account's data.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetAccessTokenAsync_Refused_EndsSessionKeepingData()
	{
		await sessions.SignInAsync(default);
		var cleared = data.ClearCount;
		clock.Advance(TimeSpan.FromMinutes(20));
		transport.RefreshFailure = new ApiError(401, "Account.Session.Refused", "No.");
		var token = await sessions.GetAccessTokenAsync(null, default);
		Assert.Null(token.Value);
		Assert.Equal(SessionState.Ended, sessions.State);
		Assert.Equal(transport.AccountId, sessions.AccountId);
		Assert.Equal(cleared, data.ClearCount);
	}

	/// <summary>
	/// Verifies that a rejected token is renewed and the call repeated once.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SendAsync_RejectedToken_RenewsAndRepeats()
	{
		await sessions.SignInAsync(default);
		transport.Refused.Add("access-1");
		var result = await new ApiClient(transport, sessions).SendAsync(Endpoints.Plan(), default);
		Assert.True(result.IsSuccess);
		Assert.Equal("GET schedule/plan access-2", transport.Calls[^1]);
	}

	/// <summary>
	/// Verifies that a call meant for another account is not made.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SendAsync_OtherAccount_IsNotSent()
	{
		await sessions.SignInAsync(default);
		var calls = transport.Calls.Count;
		var result = await new ApiClient(transport, sessions).SendAsync(Endpoints.Plan() with { AccountId = Guid.NewGuid() }, default);
		Assert.Equal(ApiError.OtherAccountCode, result.Error?.Code);
		Assert.Equal(calls, transport.Calls.Count);
	}
	#endregion

	#region Leaving Tests
	/// <summary>
	/// Verifies that sign-out tells the server and removes everything.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignOutAsync_SignedIn_ClearsPhone()
	{
		await sessions.SignInAsync(default);
		await sessions.SignOutAsync(default);
		Assert.True(transport.Calls.Contains("DELETE sessions/current access-1"));
		Assert.Null(file.Content);
		Assert.Equal(2, data.ClearCount);
		Assert.Equal(1, google.SignOutCount);
		Assert.Null(sessions.AccountId);
	}

	/// <summary>
	/// Verifies that another account signing in after an ended session removes the previous data.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignInAsync_OtherAccountAfterEnd_ClearsData()
	{
		await sessions.SignInAsync(default);
		await sessions.EndAsync(default);
		transport.AccountId = Guid.NewGuid();
		await sessions.SignInAsync(default);
		Assert.Equal(2, data.ClearCount);
	}

	/// <summary>
	/// Verifies that the same account signing in again keeps its unsent actions.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignInAsync_SameAccountAfterEnd_KeepsData()
	{
		await sessions.SignInAsync(default);
		await sessions.EndAsync(default);
		await sessions.SignInAsync(default);
		Assert.Equal(1, data.ClearCount);
	}

	/// <summary>
	/// Verifies that deleting the account removes the phone's data.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task DeleteAccountAsync_Accepted_ClearsPhone()
	{
		await sessions.SignInAsync(default);
		Assert.Null(await sessions.DeleteAccountAsync(default));
		Assert.Equal(2, data.ClearCount);
		Assert.Equal(SessionState.SignedOut, sessions.State);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => sessions.Dispose();
	#endregion
}
