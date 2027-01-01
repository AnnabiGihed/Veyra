namespace Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates the outcomes of API calls.
/// </summary>
public static class ApiResult
{
	#region Factory Methods
	/// <summary>
	/// Wraps an answer.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="value">The answer.</param>
	/// <returns>A successful result.</returns>
	public static ApiResult<T> Success<T>(T value) => new(value, error: null);

	/// <summary>
	/// Wraps a failure.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="error">The failure.</param>
	/// <returns>A failed result.</returns>
	public static ApiResult<T> Failure<T>(ApiError error) => new(value: default, error);
	#endregion
}
