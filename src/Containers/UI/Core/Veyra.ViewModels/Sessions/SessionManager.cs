namespace Veyra.ViewModels.Sessions;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the session tokens, renews them once at a time and clears account data on sign-out, deletion and
///               account change.
/// </summary>
/// <param name="transport">Calls the session endpoints.</param>
/// <param name="tokens">Stores the tokens.</param>
/// <param name="google">Picks the Google account.</param>
/// <param name="boundData">Resolves the account-bound data; resolved late because that data depends on this manager.</param>
/// <param name="clock">Tells whether the access token expired.</param>
public sealed class SessionManager(
	IApiTransport transport,
	ITokenStore tokens,
	IGoogleSignInProvider google,
	Func<IEnumerable<ISessionBoundData>> boundData,
	TimeProvider clock) : ISessionManager, IDisposable
{
	#region Constants
	/// <summary>
	/// How often a renewal that met another change is tried before giving up for now.
	/// </summary>
	private const int MaximumRenewalAttempts = 3;
	#endregion

	#region Static Instances
	/// <summary>
	/// A token this close to its end is renewed before use.
	/// </summary>
	private static readonly TimeSpan ExpiryMargin = TimeSpan.FromMinutes(1);
	#endregion

	#region Fields
	/// <summary>
	/// Guards the tokens, so that one renewal runs at a time and none can write after they were removed.
	/// </summary>
	private readonly SemaphoreSlim gate = new(1, 1);

	/// <summary>
	/// Lets one restore, sign-in, sign-out or deletion run at a time. It is apart from <see cref="gate"/> because removing the
	/// account data waits for work that may itself be waiting for a token.
	/// </summary>
	private readonly SemaphoreSlim lifecycle = new(1, 1);

	/// <summary>
	/// The stored session, or <see langword="null"/> before it is read or after signing out.
	/// </summary>
	private StoredSession? session;
	#endregion

	#region Properties
	/// <inheritdoc />
	public SessionState State { get; private set; }

	/// <inheritdoc />
	public bool IsCleanupPending { get; private set; }

	/// <inheritdoc />
	public Guid? AccountId => State is SessionState.SignedIn or SessionState.Ended ? session?.AccountId : null;
	#endregion

	#region Events
	/// <inheritdoc />
	public event EventHandler? Changed;
	#endregion

	#region ISessionManager Implementation
	/// <inheritdoc />
	public async Task RestoreAsync(CancellationToken cancellationToken)
	{
		await lifecycle.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			// A loaded session is newer than the file while a renewal is running, so it is not read again.
			if (session is not null)
			{
				return;
			}

			var stored = await tokens.ReadAsync(cancellationToken).ConfigureAwait(false);
			if (stored is null || stored.AccountId == Guid.Empty)
			{
				session = null;
				Bind(null);
				if (stored is not null)
				{
					// The marker of a removal that did not finish.
					await RemoveAccountDataAsync(cancellationToken).ConfigureAwait(false);
				}

				Move(SessionState.SignedOut);
				return;
			}

			session = stored;
			Bind(stored.AccountId);
			Move(stored.RefreshToken.Length == 0 ? SessionState.Ended : SessionState.SignedIn);
		}
		finally
		{
			lifecycle.Release();
		}
	}

	/// <inheritdoc />
	public async Task<SignInFailure> SignInAsync(CancellationToken cancellationToken)
	{
		if (!google.IsConfigured)
		{
			return SignInFailure.NotConfigured;
		}

		var challenge = await transport.SendAsync(Endpoints.CreateChallenge(), null, cancellationToken).ConfigureAwait(false);
		if (challenge.Value is null)
		{
			return SignInFailure.Failed;
		}

		var identity = await google.SignInAsync(challenge.Value.Nonce, cancellationToken).ConfigureAwait(false);
		if (identity.IdToken is null)
		{
			return identity.Failure;
		}

		return await OpenAsync(identity.IdToken, cancellationToken).ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<AccessToken> GetAccessTokenAsync(string? rejected, CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			if (State != SessionState.SignedIn || session is null)
			{
				return new AccessToken(null, ApiError.SessionEnded());
			}

			// Another caller may have renewed while this one waited.
			var isRefused = string.Equals(rejected, session.AccessToken, StringComparison.Ordinal);
			return !isRefused && IsFresh(session)
				? new AccessToken(session.AccessToken, null)
				: await RenewAsync(session, isRefused, cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			gate.Release();
		}
	}

	/// <inheritdoc />
	public async Task EndAsync(CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			await CloseAsync(cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			gate.Release();
		}
	}

	/// <inheritdoc />
	public async Task SignOutAsync(CancellationToken cancellationToken)
	{
		if (State == SessionState.SignedIn)
		{
			var token = await GetAccessTokenAsync(null, cancellationToken).ConfigureAwait(false);
			if (token.Value is not null)
			{
				// Best effort: the phone forgets the tokens even when the server cannot be told.
				await transport.SendAsync(Endpoints.DeleteSession(), token.Value, cancellationToken).ConfigureAwait(false);
			}
		}

		await ForgetAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<ApiError?> DeleteAccountAsync(CancellationToken cancellationToken)
	{
		var token = await GetAccessTokenAsync(null, cancellationToken).ConfigureAwait(false);
		if (token.Value is null)
		{
			return token.Error;
		}

		var deleted = await transport.SendAsync(Endpoints.DeleteAccount(), token.Value, cancellationToken).ConfigureAwait(false);
		if (deleted.Error is null)
		{
			await ForgetAsync(cancellationToken).ConfigureAwait(false);
		}

		return deleted.Error;
	}

	/// <inheritdoc />
	public void StartDemo()
	{
		if (State == SessionState.SignedOut)
		{
			Move(SessionState.Demo);
		}
	}

	/// <inheritdoc />
	public void StopDemo()
	{
		if (State == SessionState.Demo)
		{
			Move(SessionState.SignedOut);
		}
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		gate.Dispose();
		lifecycle.Dispose();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether it is fresh.
	/// </summary>
	/// <param name="current">The stored session being checked.</param>
	/// <returns>Whether the access token is still valid for longer than the safety margin.</returns>
	private bool IsFresh(StoredSession current) => current.AccessTokenExpiresAtUtc - ExpiryMargin > clock.GetUtcNow();

	/// <summary>
	/// Creates the session of a picked Google account.
	/// </summary>
	/// <param name="idToken">The identity token.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Why it failed, or <see cref="SignInFailure.None"/>.</returns>
	private async Task<SignInFailure> OpenAsync(string idToken, CancellationToken cancellationToken)
	{
		var created = await transport.SendAsync(Endpoints.CreateSession(new CreateSessionRequest(idToken)), null, cancellationToken).ConfigureAwait(false);
		if (created.Value is null)
		{
			return SignInFailure.Failed;
		}

		var profile = await transport.SendAsync(Endpoints.Account(), created.Value.AccessToken, cancellationToken).ConfigureAwait(false);
		if (profile.Value is null)
		{
			return SignInFailure.Failed;
		}

		var opened = new StoredSession(profile.Value.AccountId, created.Value.AccessToken, created.Value.AccessTokenExpiresAtUtc, created.Value.RefreshToken);
		await StartAsync(opened, cancellationToken).ConfigureAwait(false);
		return SignInFailure.None;
	}

	/// <summary>
	/// Takes over a new session. Data stays only when the stored session proves it is this account's.
	/// </summary>
	/// <param name="opened">The new session.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the account is signed in.</returns>
	private async Task StartAsync(StoredSession opened, CancellationToken cancellationToken)
	{
		await lifecycle.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			var previous = session ?? await tokens.ReadAsync(cancellationToken).ConfigureAwait(false);
			if (previous?.AccountId != opened.AccountId)
			{
				Bind(null);
				IsCleanupPending = !await ClearBoundDataAsync(cancellationToken).ConfigureAwait(false);
			}

			await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
			try
			{
				session = opened;

				// The server already opened this session, so it is saved even when the caller stopped waiting.
				await tokens.WriteAsync(opened, CancellationToken.None).ConfigureAwait(false);
			}
			finally
			{
				gate.Release();
			}

			Bind(opened.AccountId);
			Move(SessionState.SignedIn);
		}
		finally
		{
			lifecycle.Release();
		}
	}

	/// <summary>
	/// Renews the access token. Only a refusal of the refresh token ends the session; every other failure keeps it.
	/// </summary>
	/// <param name="current">The session.</param>
	/// <param name="isRefused">Whether the server refused the current access token.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The token or the reason there is none.</returns>
	private async Task<AccessToken> RenewAsync(StoredSession current, bool isRefused, CancellationToken cancellationToken)
	{
		var request = Endpoints.RefreshSession(new RefreshSessionRequest(current.RefreshToken));
		var renewed = await transport.SendAsync(request, null, cancellationToken).ConfigureAwait(false);
		for (var attempt = 1; attempt < MaximumRenewalAttempts && renewed.Error?.Status == 409; attempt++)
		{
			renewed = await transport.SendAsync(request, null, cancellationToken).ConfigureAwait(false);
		}

		if (renewed.Value is { } pair)
		{
			session = current with { AccessToken = pair.AccessToken, AccessTokenExpiresAtUtc = pair.AccessTokenExpiresAtUtc, RefreshToken = pair.RefreshToken };

			// The server already replaced the old refresh token, so a caller that stopped waiting may not lose the new one.
			await tokens.WriteAsync(session, CancellationToken.None).ConfigureAwait(false);
			return new AccessToken(pair.AccessToken, null);
		}

		if (renewed.Error is { Status: 401 })
		{
			await CloseAsync(CancellationToken.None).ConfigureAwait(false);
			return new AccessToken(null, ApiError.SessionEnded());
		}

		var isUsable = !isRefused && current.AccessTokenExpiresAtUtc > clock.GetUtcNow();
		var failure = renewed.Error is { IsTransient: true } transient ? transient : ApiError.RenewalUnavailable();
		return isUsable ? new AccessToken(current.AccessToken, null) : new AccessToken(null, failure);
	}

	/// <summary>
	/// Removes the session and everything of the account from the phone.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the session and the data on the phone are gone.</returns>
	private async Task CloseAsync(CancellationToken cancellationToken)
	{
		if (State != SessionState.SignedIn || session is null)
		{
			return;
		}

		session = session with { AccessToken = string.Empty, RefreshToken = string.Empty };
		await tokens.WriteAsync(session, cancellationToken).ConfigureAwait(false);
		Move(SessionState.Ended);
	}

	/// <summary>
	/// Signs the phone out: the tokens go first, then everything bound to the account.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when every store was tried.</returns>
	private async Task ForgetAsync(CancellationToken cancellationToken)
	{
		await lifecycle.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
			try
			{
				// Nothing may read or write for the account while its data is being removed.
				session = null;
				State = SessionState.SignedOut;
				await DropTokensAsync(cancellationToken).ConfigureAwait(false);
			}
			finally
			{
				gate.Release();
			}

			Bind(null);
			await RemoveAccountDataAsync(cancellationToken).ConfigureAwait(false);
			await google.SignOutAsync(cancellationToken).ConfigureAwait(false);
			Move(SessionState.SignedOut);
		}
		finally
		{
			lifecycle.Release();
		}
	}

	/// <summary>
	/// Replaces the tokens with a marker without account or tokens, which makes the next start finish an interrupted removal.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when no token is stored.</returns>
	private async Task DropTokensAsync(CancellationToken cancellationToken)
	{
		try
		{
			await tokens.WriteAsync(new StoredSession(Guid.Empty, string.Empty, DateTimeOffset.MinValue, string.Empty), cancellationToken).ConfigureAwait(false);
		}
		catch (IOException)
		{
			// Without room for the marker the tokens must still go.
			await tokens.DeleteAsync(cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Removes the account data and keeps the marker while something is left.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when every store was tried.</returns>
	private async Task RemoveAccountDataAsync(CancellationToken cancellationToken)
	{
		var isClean = await ClearBoundDataAsync(cancellationToken).ConfigureAwait(false);
		IsCleanupPending = !isClean;
		if (isClean)
		{
			await tokens.DeleteAsync(cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Clears every store, also when one of them fails.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether all of them succeeded.</returns>
	private async Task<bool> ClearBoundDataAsync(CancellationToken cancellationToken)
	{
		var isClean = true;
		foreach (var data in boundData())
		{
			try
			{
				await data.ClearAsync(cancellationToken).ConfigureAwait(false);
			}
			catch (Exception exception) when (exception is not OperationCanceledException)
			{
				// Reported through IsCleanupPending; one failing store must not keep the others.
				isClean = false;
			}
		}

		return isClean;
	}

	/// <summary>
	/// Tells every store whose data may be read.
	/// </summary>
	/// <param name="accountId">The account, or null.</param>
	private void Bind(Guid? accountId)
	{
		foreach (var data in boundData())
		{
			data.Bind(accountId);
		}
	}

	/// <summary>
	/// Changes the state and tells the screens.
	/// </summary>
	/// <param name="state">The new state.</param>
	private void Move(SessionState state)
	{
		State = state;
		Changed?.Invoke(this, EventArgs.Empty);
	}
	#endregion
}
