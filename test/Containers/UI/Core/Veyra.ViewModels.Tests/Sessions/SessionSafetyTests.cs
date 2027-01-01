namespace Veyra.ViewModels.Tests.Sessions;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies renewal failures, the separation of accounts, removal that partly fails and races with sign-out.
/// </summary>
public sealed class SessionSafetyTests : IDisposable
{
	#region Fields
	/// <summary>
	/// The controllable time.
	/// </summary>
	private readonly FakeTimeProvider clock = new(new DateTimeOffset(2026, 12, 29, 8, 0, 0, TimeSpan.Zero));

	/// <summary>
	/// The protected file in memory.
	/// </summary>
	private readonly MemoryFile file = new();

	/// <summary>
	/// The cache file in memory.
	/// </summary>
	private readonly MemoryFile cacheFile = new();

	/// <summary>
	/// The fake account picker.
	/// </summary>
	private readonly FakeGoogle google = new();

	/// <summary>
	/// The fake transport.
	/// </summary>
	private readonly FakeTransport transport;

	/// <summary>
	/// The read cache.
	/// </summary>
	private readonly ProtectedReadCache cache;

	/// <summary>
	/// A store whose removal can fail.
	/// </summary>
	private readonly FailingData failing = new() { IsFailing = false };

	/// <summary>
	/// Counts the removals.
	/// </summary>
	private readonly RecordingData recording = new();

	/// <summary>
	/// The session under test or its stand-in.
	/// </summary>
	private readonly SessionManager sessions;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SessionSafetyTests"/> class with a real read cache among the account data.
	/// </summary>
	public SessionSafetyTests()
	{
		transport = new FakeTransport(clock);
		cache = new ProtectedReadCache(cacheFile, NullLogger<ProtectedReadCache>.Instance);
		sessions = Create();
	}
	#endregion

	#region Renewal Tests
	/// <summary>
	/// Verifies that only a 401 ends the session.
	/// </summary>
	/// <param name="status">The case value.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(400)]
	[InlineData(403)]
	[InlineData(404)]
	[InlineData(409)]
	[InlineData(500)]
	public async Task GetAccessTokenAsync_RefreshFailsOtherThan401_KeepsSession(int status)
	{
		await SignInAndExpireAsync();
		transport.RefreshFailure = new ApiError(status, "Some.Code", "No.");

		var token = await sessions.GetAccessTokenAsync(null, default);

		Assert.Null(token.Value);
		Assert.True(token.Error?.IsTransient);
		Assert.Equal(SessionState.SignedIn, sessions.State);
	}

	/// <summary>
	/// Verifies that a 401 of the refresh call ends the session and keeps the data.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetAccessTokenAsync_Refresh401_EndsSession()
	{
		await SignInAndExpireAsync();
		var cleared = recording.ClearCount;
		transport.RefreshFailure = new ApiError(401, "Account.Session.Refused", "No.");

		await sessions.GetAccessTokenAsync(null, default);

		Assert.Equal(SessionState.Ended, sessions.State);
		Assert.Equal(cleared, recording.ClearCount);
	}

	/// <summary>
	/// Verifies that a conflict is retried at once.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetAccessTokenAsync_OneConflict_RenewsAtOnce()
	{
		await SignInAndExpireAsync();
		transport.RefreshFailures.Enqueue(new ApiError(409, ApiError.ConcurrencyCode, "Again."));

		var token = await sessions.GetAccessTokenAsync(null, default);

		Assert.Equal("access-2", token.Value);
		Assert.Equal(2, transport.RefreshTokens.Count);
	}

	/// <summary>
	/// Verifies that after a lost answer the same refresh token is presented again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetAccessTokenAsync_LostAnswer_PresentsTheSameTokenAgain()
	{
		await SignInAndExpireAsync();
		transport.RefreshFailures.Enqueue(ApiError.Unreachable());

		await sessions.GetAccessTokenAsync(null, default);
		var token = await sessions.GetAccessTokenAsync(null, default);

		Assert.NotNull(token.Value);
		Assert.Equal(["refresh-1", "refresh-1"], transport.RefreshTokens);
	}

	/// <summary>
	/// Verifies that the new refresh token is saved when the caller stops waiting after the server answered.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task GetAccessTokenAsync_CancelledAfterTheAnswer_SavesTheNewToken()
	{
		await SignInAndExpireAsync();
		using var caller = new CancellationTokenSource();
		transport.OnRefresh = caller.Cancel;
		await sessions.GetAccessTokenAsync(null, caller.Token);
		using var restarted = Create();
		await restarted.RestoreAsync(default);
		clock.Advance(TimeSpan.FromMinutes(20));
		await restarted.GetAccessTokenAsync(null, default);
		Assert.Equal("refresh-2", transport.RefreshTokens[^1]);
	}

	/// <summary>
	/// Verifies that a session file that cannot be opened for a moment is kept and signs nobody out.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task RestoreAsync_ProtectorFailsForAMoment_KeepsTheSession()
	{
		await sessions.SignInAsync(default);
		var stored = file.Content;
		file.IsUnavailable = true;
		using var restarted = Create();
		await Assert.ThrowsAsync<IOException>(() => restarted.RestoreAsync(default));
		file.IsUnavailable = false;
		await restarted.RestoreAsync(default);
		Assert.Equal(SessionState.SignedIn, restarted.State);
		Assert.Equal(stored, file.Content);
	}

	/// <summary>
	/// Verifies that a sign-out during a renewal leaves no token behind.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignOutAsync_DuringRefresh_LeavesNoTokens()
	{
		await SignInAndExpireAsync();
		var answer = new TaskCompletionSource();
		transport.HoldRefresh = answer.Task;
		var renewing = sessions.GetAccessTokenAsync(null, default);

		var leaving = sessions.SignOutAsync(default);
		answer.SetResult();
		await Task.WhenAll(renewing, leaving);

		Assert.Null(file.Content);
		Assert.Equal(SessionState.SignedOut, sessions.State);
	}
	#endregion

	#region Account Separation Tests
	/// <summary>
	/// Verifies that after a damaged session file another account finds none of the earlier data.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignInAsync_DamagedSessionFile_ClearsEarlierData()
	{
		await sessions.SignInAsync(default);
		await cache.WriteAsync("account", new RefreshSessionRequest("of-the-first"), default);
		file.IsDamaged = true;
		using var restarted = Create();
		await restarted.RestoreAsync(default);
		transport.AccountId = Guid.NewGuid();

		await restarted.SignInAsync(default);

		Assert.Null(cacheFile.Content);
	}

	/// <summary>
	/// Verifies that a cache file is only read by the account that wrote it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReadAsync_CacheOfAnotherAccount_IsNotRead()
	{
		cache.Bind(Guid.NewGuid());
		await cache.WriteAsync("account", new RefreshSessionRequest("secret"), default);

		cache.Bind(Guid.NewGuid());

		Assert.Null(await cache.ReadAsync<RefreshSessionRequest>("account", default));
	}

	/// <summary>
	/// Verifies that a cache write that started before a clear cannot bring data back.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ClearAsync_DuringCacheWrite_LeavesNothing()
	{
		cache.Bind(Guid.NewGuid());
		var release = new TaskCompletionSource();
		cacheFile.HoldRead = release.Task;
		var writing = cache.WriteAsync("account", new RefreshSessionRequest("secret"), default);

		var clearing = cache.ClearAsync(default);
		release.SetResult();
		await Task.WhenAll(writing, clearing);

		Assert.Null(cacheFile.Content);
	}
	#endregion

	#region Removal Tests
	/// <summary>
	/// Verifies that one failing store does not keep the others and the next start tries again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignOutAsync_StoreFails_ClearsTheRestAndRetriesAtStart()
	{
		await sessions.SignInAsync(default);
		var cleared = recording.ClearCount;
		failing.IsFailing = true;

		await sessions.SignOutAsync(default);

		Assert.True(sessions.IsCleanupPending);
		Assert.Equal(cleared + 1, recording.ClearCount);
		using var restarted = Create();
		failing.IsFailing = false;
		await restarted.RestoreAsync(default);
		Assert.Equal(SessionState.SignedOut, restarted.State);
		Assert.False(restarted.IsCleanupPending);
		Assert.Equal(cleared + 2, recording.ClearCount);
		Assert.Null(file.Content);
	}
	#endregion

	#region Logging Tests
	/// <summary>
	/// Verifies that no type that carries a token prints it.
	/// </summary>
	[Fact]
	public void ToString_TokenCarriers_HideTokens()
	{
		object[] carriers =
		[
			new StoredSession(Guid.NewGuid(), "secret-a", clock.GetUtcNow(), "secret-r"),
			new AccessToken("secret-a", null),
			new SessionTokens("secret-a", clock.GetUtcNow(), "secret-r"),
			new RefreshSessionRequest("secret-r"),
		];

		Assert.All(carriers, carrier => Assert.DoesNotContain("secret", carrier.ToString(), StringComparison.Ordinal));
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		sessions.Dispose();
		cache.Dispose();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a manager over the same stores, as a restart does.
	/// </summary>
	/// <returns>A session manager over the fakes, as after a restart of the app.</returns>
	private SessionManager Create() => new(transport, new ProtectedTokenStore(file), google, () => [failing, cache, recording], clock);

	/// <summary>
	/// Signs in and lets the access token expire.
	/// </summary>
	/// <returns>A task that completes when done.</returns>
	private async Task SignInAndExpireAsync()
	{
		await sessions.SignInAsync(default).ConfigureAwait(false);
		clock.Advance(TimeSpan.FromMinutes(20));
	}
	#endregion
}
