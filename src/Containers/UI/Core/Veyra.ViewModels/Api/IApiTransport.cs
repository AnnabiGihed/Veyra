namespace Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends one call as given, with the credential given, without managing a session.
/// </summary>
public interface IApiTransport
{
	#region Methods
	/// <summary>
	/// Sends the call once.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="request">The call.</param>
	/// <param name="accessToken">The bearer token, or null for an anonymous call.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer or the failure; a missing answer is <see cref="ApiError.Unreachable"/>.</returns>
	Task<ApiResult<T>> SendAsync<T>(ApiRequest<T> request, string? accessToken, CancellationToken cancellationToken);
	#endregion
}
