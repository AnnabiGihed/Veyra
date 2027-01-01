namespace Veyra.Shared.Tests.Fakes;

using Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Answers calls by their answer type, or fails or waits as the test says.
/// </summary>
public sealed class FakeApi : IApiClient
{
	#region Properties
	/// <summary>
	/// Gets the answers by type.
	/// </summary>
	public IDictionary<Type, object> Answers { get; } = new Dictionary<Type, object>();

	/// <summary>
	/// Gets or sets the failure of every call, or null.
	/// </summary>
	public ApiError? Failure { get; set; }

	/// <summary>
	/// Gets or sets the failure of calls that change something, while reads still answer, or null.
	/// </summary>
	public ApiError? ChangeFailure { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether calls never answer.
	/// </summary>
	public bool IsSilent { get; set; }

	/// <summary>
	/// Gets the calls made.
	/// </summary>
	public IList<string> Calls { get; } = [];

	/// <summary>
	/// Gets the bodies sent, one for each call that has one.
	/// </summary>
	public IList<object> Bodies { get; } = [];
	#endregion

	#region IApiClient Implementation
	/// <inheritdoc />
	public async Task<ApiResult<T>> SendAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken)
	{
		Calls.Add($"{request.Method} {request.Path}");
		if (request.Body is { } body)
		{
			Bodies.Add(body);
		}

		if (IsSilent)
		{
			await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(false);
		}

		var failure = Failure ?? (request.Method == HttpMethod.Get ? null : ChangeFailure);
		if (failure is not null)
		{
			return ApiResult.Failure<T>(failure);
		}

		return Answers.TryGetValue(typeof(T), out var answer)
			? ApiResult.Success((T?)answer)
			: ApiResult.Failure<T>(new ApiError(404, "Http.404", "Nothing."));
	}
	#endregion
}
