namespace Veyra.Application.Features.Shared;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Passes a failure on under another result type, keeping its error and kind.
/// </summary>
public static class ResultForwarding
{
	#region Public Methods
	/// <summary>
	/// Passes a failure on as a failure with a value type.
	/// </summary>
	/// <typeparam name="T">The value type.</typeparam>
	/// <param name="failed">The failed result.</param>
	/// <returns>The same failure.</returns>
	public static Result<T> ForwardFailure<T>(this Result failed)
	{
		ArgumentNullException.ThrowIfNull(failed);
		return Result.Failure<T>(failed.Error, failed.ResultExceptionType);
	}

	/// <summary>
	/// Passes a failure on without a value type.
	/// </summary>
	/// <param name="failed">The failed result.</param>
	/// <returns>The same failure.</returns>
	public static Result ForwardFailure(this Result failed)
	{
		ArgumentNullException.ThrowIfNull(failed);
		return Result.Failure(failed.Error, failed.ResultExceptionType);
	}
	#endregion
}
