namespace Veyra.ViewModels.Tests.Fakes;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for the API's session endpoints.
/// </summary>
/// <param name="clock">Dates the issued tokens.</param>
public sealed class FakeTransport(TimeProvider clock) : IApiTransport
{
	#region Fields
	/// <summary>
	/// Counts the token pairs handed out, so each is different.
	/// </summary>
	private int issued;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the calls as path and bearer token.
	/// </summary>
	public IList<string> Calls { get; } = [];

	/// <summary>
	/// Gets or sets the account of the next sign-in.
	/// </summary>
	public Guid AccountId { get; set; } = Guid.NewGuid();

	/// <summary>
	/// Gets or sets how a renewal fails, or null when it works.
	/// </summary>
	public ApiError? RefreshFailure { get; set; }

	/// <summary>
	/// Gets failures of the next refresh calls, one each.
	/// </summary>
	public Queue<ApiError> RefreshFailures { get; } = new();

	/// <summary>
	/// Gets the refresh tokens presented, in order.
	/// </summary>
	public IList<string> RefreshTokens { get; } = [];

	/// <summary>
	/// Gets or sets a task a refresh call waits for before it answers.
	/// </summary>
	public Task? HoldRefresh { get; set; }

	/// <summary>
	/// Gets or sets what happens when the server has answered a renewal.
	/// </summary>
	public Action? OnRefresh { get; set; }

	/// <summary>
	/// Gets the access token the other endpoints refuse.
	/// </summary>
	public ISet<string> Refused { get; } = new HashSet<string>(StringComparer.Ordinal);
	#endregion

	#region IApiTransport Implementation
	/// <inheritdoc />
	public async Task<ApiResult<T>> SendAsync<T>(ApiRequest<T> request, string? accessToken, CancellationToken cancellationToken)
	{
		Calls.Add($"{request.Method} {request.Path} {accessToken}");
		await Task.Yield();
		if (accessToken is not null && Refused.Contains(accessToken))
		{
			return ApiResult.Failure<T>(new ApiError(401, "Http.401", "No."));
		}

		if (request.Body is RefreshSessionRequest refresh)
		{
			RefreshTokens.Add(refresh.RefreshToken);
			await (HoldRefresh ?? Task.CompletedTask).ConfigureAwait(false);
			if ((RefreshFailures.TryDequeue(out var next) ? next : RefreshFailure) is { } failure)
			{
				return ApiResult.Failure<T>(failure);
			}
		}

		if (request.Body is RefreshSessionRequest)
		{
			OnRefresh?.Invoke();
		}

		object? answer = request.Path switch
		{
			"sessions/challenges" => new SignInChallenge("nonce", clock.GetUtcNow().AddMinutes(5)),
			"sessions" or "sessions/refresh" => Tokens(),
			"account" when request.Method == HttpMethod.Get => new AccountProfile(AccountId, AppLanguage.English, "Europe/Brussels", clock.GetUtcNow(), 1),
			_ => null,
		};
		return ApiResult.Success((T?)answer);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tokenses.
	/// </summary>
	/// <returns>A new pair of fictional tokens.</returns>
	private SessionTokens Tokens()
	{
		issued++;
		return new SessionTokens($"access-{issued}", clock.GetUtcNow().AddMinutes(10), $"refresh-{issued}");
	}
	#endregion
}
