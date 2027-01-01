namespace Veyra.ViewModels.Api;

using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds the session to every call and renews it once when the server rejects the access token.
/// </summary>
/// <param name="transport">Sends the calls.</param>
/// <param name="sessions">Holds the session.</param>
public sealed class ApiClient(IApiTransport transport, ISessionManager sessions) : IApiClient
{
	#region IApiClient Implementation
	/// <inheritdoc />
	public async Task<ApiResult<T>> SendAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request);
		var token = await sessions.GetAccessTokenAsync(null, cancellationToken).ConfigureAwait(false);
		if (token.Value is null)
		{
			return ApiResult.Failure<T>(token.Error ?? ApiError.SessionEnded());
		}

		var account = sessions.AccountId;
		if (request.AccountId is { } required && required != account)
		{
			return ApiResult.Failure<T>(ApiError.OtherAccount());
		}

		var result = await transport.SendAsync(request, token.Value, cancellationToken).ConfigureAwait(false);
		if (result.Error?.Status == 401)
		{
			result = await RetryAsync(request, token.Value, cancellationToken).ConfigureAwait(false);
		}

		// An answer that arrives after the account changed must not reach the next person's screens or files.
		return sessions.AccountId == account ? result : ApiResult.Failure<T>(ApiError.OtherAccount());
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Initializes a new instance of the <see cref="Task"/> class.
	/// </summary>
	/// <param name="request">The call to repeat with a new token.</param>
	/// <param name="rejected">The access token the server refused, so that it is not handed out again.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <typeparam name="T">The value type.</typeparam>
	/// <returns>The answer to the repeated call; a second refusal ends the session.</returns>
	private async Task<ApiResult<T>> RetryAsync<T>(ApiRequest<T> request, string rejected, CancellationToken cancellationToken)
	{
		var token = await sessions.GetAccessTokenAsync(rejected, cancellationToken).ConfigureAwait(false);
		if (token.Value is null)
		{
			return ApiResult.Failure<T>(token.Error ?? ApiError.SessionEnded());
		}

		var result = await transport.SendAsync(request, token.Value, cancellationToken).ConfigureAwait(false);
		if (result.Error?.Status != 401)
		{
			return result;
		}

		await sessions.EndAsync(cancellationToken).ConfigureAwait(false);
		return ApiResult.Failure<T>(ApiError.SessionEnded());
	}
	#endregion
}
