namespace Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the answer of an API call or the reason it failed.
/// </summary>
/// <typeparam name="T">The answer type.</typeparam>
public sealed class ApiResult<T>
{
	#region Properties
	/// <summary>
	/// Gets the answer of a successful call; null when it had no content.
	/// </summary>
	public T? Value { get; }

	/// <summary>
	/// Gets why the call failed, or null when it succeeded.
	/// </summary>
	public ApiError? Error { get; }

	/// <summary>
	/// Gets a value indicating whether the call succeeded.
	/// </summary>
	public bool IsSuccess => Error is null;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ApiResult{T}"/> class.
	/// </summary>
	/// <param name="value">The answer.</param>
	/// <param name="error">The failure.</param>
	internal ApiResult(T? value, ApiError? error)
	{
		Value = value;
		Error = error;
	}
	#endregion
}
