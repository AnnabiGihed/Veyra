namespace Veyra.ViewModels.Demo;

using Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Answers the reads of the demo from fictional data and refuses every change.
/// </summary>
/// <param name="data">The fictional records.</param>
public sealed class DemoApiClient(DemoData data) : IApiClient
{
	#region IApiClient Implementation
	/// <inheritdoc />
	public Task<ApiResult<T>> SendAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request);
		cancellationToken.ThrowIfCancellationRequested();
		if (request.Method != HttpMethod.Get)
		{
			return Task.FromResult(ApiResult.Failure<T>(ApiError.Demo()));
		}

		return Task.FromResult(data.Find(typeof(T)) is T answer
			? ApiResult.Success(answer)
			: ApiResult.Failure<T>(new ApiError(404, "Http.404", "The demo has no such record.")));
	}
	#endregion
}
