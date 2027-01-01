namespace Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the answer of an API call or the reason it failed. A failure is normal and never an exception.
/// </summary>
/// <typeparam name="T">The type of the answer.</typeparam>
public sealed class ApiResult<T>
{
	#region Properties
	/// <summary>
	/// Gets the answer; meaningful only on success.
	/// </summary>
	public T? Value { get; }

	/// <summary>
	/// Gets the failure, or nothing on success.
	/// </summary>
	public ApiError? Error { get; }

	/// <summary>
	/// Gets a value indicating whether the call succeeded.
	/// </summary>
	public bool IsSuccess => Error is null;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ApiResult{T}"/> class from an outcome; use <see cref="ApiResult"/>.
	/// </summary>
	/// <param name="value">The answer.</param>
	/// <param name="error">The failure, or nothing.</param>
	internal ApiResult(T? value, ApiError? error)
	{
		Value = value;
		Error = error;
	}
	#endregion
}
