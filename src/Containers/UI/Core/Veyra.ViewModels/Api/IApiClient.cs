namespace Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Makes calls on behalf of whoever is using the app.
/// </summary>
public interface IApiClient
{
	#region Methods
	/// <summary>
	/// Makes the call with the current session, renewing it once when the server rejects it.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="request">The call.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer or the failure.</returns>
	Task<ApiResult<T>> SendAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken);
	#endregion
}
