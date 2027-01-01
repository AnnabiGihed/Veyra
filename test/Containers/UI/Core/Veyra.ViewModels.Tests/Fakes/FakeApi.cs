namespace Veyra.ViewModels.Tests.Fakes;

using Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records the calls and answers each with the next scripted failure, or success when none is left.
/// </summary>
public sealed class FakeApi : IApiClient
{
	#region Properties
	/// <summary>
	/// Gets the calls made as method and path.
	/// </summary>
	public IList<string> Calls { get; } = [];

	/// <summary>
	/// Gets the bodies sent.
	/// </summary>
	public IList<object?> Bodies { get; } = [];

	/// <summary>
	/// Gets the failures still to give; a null entry is a success.
	/// </summary>
	public Queue<ApiError?> Failures { get; } = new();

	/// <summary>
	/// Gets the answers by path.
	/// </summary>
	public IDictionary<string, object> Answers { get; } = new Dictionary<string, object>(StringComparer.Ordinal);
	#endregion

	#region Hooks
	/// <summary>
	/// Gets or sets something that happens while the server is answering.
	/// </summary>
	public Action? OnSend { get; set; }
	#endregion

	#region IApiClient Implementation
	/// <inheritdoc />
	public Task<ApiResult<T>> SendAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken)
	{
		Calls.Add($"{request.Method} {request.Path}");
		Bodies.Add(request.Body);
		OnSend?.Invoke();
		if (Failures.TryDequeue(out var failure) && failure is not null)
		{
			return Task.FromResult(ApiResult.Failure<T>(failure));
		}

		var answer = Answers.TryGetValue(request.Path, out var known) ? (T)known : default;
		return Task.FromResult(ApiResult.Success(answer));
	}
	#endregion
}
