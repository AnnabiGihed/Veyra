namespace Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates the outcomes of API calls.
/// </summary>
public static class ApiResult
{
	#region Factory Methods
	/// <summary>
	/// A successful call.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="value">The answer; null for an answer without content.</param>
	/// <returns>The outcome.</returns>
	public static ApiResult<T> Success<T>(T? value) => new(value, null);

	/// <summary>
	/// A failed call.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="error">Why it failed.</param>
	/// <returns>The outcome.</returns>
	public static ApiResult<T> Failure<T>(ApiError error) => new(default, error);
	#endregion
}
