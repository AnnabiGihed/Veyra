namespace Veyra.Web.Features.Authentication;

using System.Net;
using Veyra.Web.Features.Shared.Api;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the access token of a staff session and renews it once, however many calls find it expired at the same
///               time.
/// </summary>
/// <param name="sessions">The staff sessions.</param>
/// <param name="api">The sign-in endpoints.</param>
/// <param name="clock">The clock.</param>
public sealed class StaffTokenService(IStaffSessionStore sessions, SessionClient api, TimeProvider clock)
{
	#region Constants
	/// <summary>
	/// The attempts of one refresh while the API reports a concurrent change.
	/// </summary>
	private const int ConflictAttempts = 3;
	#endregion

	#region Static Instances
	/// <summary>
	/// The time before its expiry at which a token is renewed, so that it does not expire on the way.
	/// </summary>
	private static readonly TimeSpan ExpiryMargin = TimeSpan.FromSeconds(30);

	/// <summary>
	/// How long a failed refresh answers for its token, so that the calls that waited for it do not each send the token
	/// again: after a lost answer it may be spent, and every attempt counts against the sign-in limit of the API.
	/// </summary>
	private static readonly TimeSpan FailureMemory = TimeSpan.FromSeconds(10);

	/// <summary>
	/// The wait before the next attempt when the API changed the session at the same time.
	/// </summary>
	private static readonly TimeSpan ConflictPause = TimeSpan.FromMilliseconds(100);
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the access token to call with, renewing one that is about to expire.
	/// </summary>
	/// <param name="key">The session.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The token, or why there is none.</returns>
	public async Task<AccessTokenLease> GetAccessTokenAsync(string key, CancellationToken cancellationToken)
	{
		var session = sessions.Find(key);
		if (session is null)
		{
			return AccessTokenLease.Ended;
		}

		var tokens = session.Tokens;
		if (tokens.AccessTokenExpiresAtUtc > clock.GetUtcNow() + ExpiryMargin)
		{
			return new AccessTokenLease(tokens.AccessToken, IsEnded: false);
		}

		var renewed = await RenewAsync(key, tokens.AccessToken, cancellationToken).ConfigureAwait(false);

		// The margin is only a precaution: a token that has not expired yet still works while renewing fails.
		return renewed == AccessTokenLease.Unavailable && tokens.AccessTokenExpiresAtUtc > clock.GetUtcNow()
			? new AccessTokenLease(tokens.AccessToken, IsEnded: false)
			: renewed;
	}

	/// <summary>
	/// Replaces a token that expired or was refused. Calls of one session wait for each other, so that the single-use
	/// refresh token is spent once.
	/// </summary>
	/// <param name="key">The session.</param>
	/// <param name="refusedToken">The token to replace.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The new token, or why there is none.</returns>
	public async Task<AccessTokenLease> RenewAsync(string key, string refusedToken, CancellationToken cancellationToken)
	{
		var session = sessions.Find(key);
		if (session is null)
		{
			return AccessTokenLease.Ended;
		}

		await session.RenewalLock.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			if (sessions.Find(key) is null)
			{
				return AccessTokenLease.Ended;
			}

			var tokens = session.Tokens;
			return string.Equals(tokens.AccessToken, refusedToken, StringComparison.Ordinal)
				? await RefreshAsync(key, session, tokens).ConfigureAwait(false)
				: new AccessTokenLease(tokens.AccessToken, IsEnded: false);
		}
		finally
		{
			session.RenewalLock.Release();
		}
	}

	/// <summary>
	/// Asks the API to end its session, with whatever token is left, and ends the sign-in here whatever becomes of that call.
	/// </summary>
	/// <param name="key">The session.</param>
	/// <param name="cancellationToken">A token to cancel the call to the API; the sign-in ends here all the same.</param>
	/// <returns>A task that completes when the sign-in is over.</returns>
	public async Task EndAsync(string key, CancellationToken cancellationToken)
	{
		try
		{
			if (sessions.Find(key) is { } session)
			{
				var lease = await GetAccessTokenAsync(key, cancellationToken).ConfigureAwait(false);
				await api.DeleteAsync(lease.AccessToken ?? session.Tokens.AccessToken, session.ClientAddress, cancellationToken).ConfigureAwait(false);
			}
		}
		finally
		{
			sessions.Remove(key);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Spends the refresh token once.
	/// </summary>
	/// <param name="key">The session.</param>
	/// <param name="session">Its entry.</param>
	/// <param name="tokens">Its tokens.</param>
	/// <returns>The new token, or why there is none.</returns>
	private async Task<AccessTokenLease> RefreshAsync(string key, StaffSession session, SessionTokens tokens)
	{
		if (session.IsRefreshDeferred(tokens.RefreshToken, clock.GetUtcNow()))
		{
			return AccessTokenLease.Unavailable;
		}

		var refreshed = await SendRefreshAsync(tokens.RefreshToken, session.ClientAddress).ConfigureAwait(false);
		if (refreshed is { IsSuccess: true, Value: { } renewed })
		{
			session.Replace(renewed);
			return new AccessTokenLease(renewed.AccessToken, IsEnded: false);
		}

		if (IsRefusal(refreshed.Error))
		{
			sessions.Remove(key);
			return AccessTokenLease.Ended;
		}

		session.DeferRefresh(tokens.RefreshToken, clock.GetUtcNow() + FailureMemory);
		return AccessTokenLease.Unavailable;
	}

	/// <summary>
	/// Asks for new tokens, again when the API reports a concurrent change: nothing was spent then.
	/// </summary>
	/// <param name="refreshToken">The unspent refresh token.</param>
	/// <param name="visitor">The address of the sign-in, or nothing.</param>
	/// <returns>The last answer.</returns>
	private async Task<ApiResult<SessionTokens>> SendRefreshAsync(string refreshToken, IPAddress? visitor)
	{
		var attempt = 1;
		while (true)
		{
			// The calls that wait share this attempt, so it does not end with the one that started it.
			var answer = await api.RefreshAsync(refreshToken, visitor, CancellationToken.None).ConfigureAwait(false);
			if (answer.Error?.Status != (int)HttpStatusCode.Conflict || attempt >= ConflictAttempts)
			{
				return answer;
			}

			attempt++;
			await Task.Delay(ConflictPause, CancellationToken.None).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Tells a refusal that ends the sign-in from a failure after which the token may still be unspent: no answer, a
	/// limit or a concurrent change.
	/// </summary>
	/// <param name="error">The failure.</param>
	/// <returns><see langword="true"/> when the sign-in is over.</returns>
	private static bool IsRefusal(ApiError? error) =>
		error is { Status: >= 400 and < 500 }
		&& error.Status is not ((int)HttpStatusCode.TooManyRequests or (int)HttpStatusCode.Conflict);
	#endregion
}
