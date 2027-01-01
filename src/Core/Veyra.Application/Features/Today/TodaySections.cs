namespace Veyra.Application.Features.Today;

using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns the answer of a module query into a section: a missing or conflicting record is an empty section with
///               the error code as reason, any other failure stays a failure.
/// </summary>
public static class TodaySections
{
	#region Constants
	/// <summary>
	/// The reason of a date without anything planned.
	/// </summary>
	public const string NothingPlanned = "NothingPlanned";
	#endregion

	#region Public Methods
	/// <summary>
	/// Adds a section from a query.
	/// </summary>
	/// <typeparam name="T">The answer of the query.</typeparam>
	/// <param name="result">The answer.</param>
	/// <param name="filled">Builds the section from a value.</param>
	/// <param name="empty">Builds the empty section from a reason.</param>
	/// <returns>The day with the section, or the failure.</returns>
	public static Result<TodayView> From<T>(Result<T> result, Func<T, TodayView> filled, Func<string, TodayView> empty)
	{
		ArgumentNullException.ThrowIfNull(result);
		ArgumentNullException.ThrowIfNull(filled);
		ArgumentNullException.ThrowIfNull(empty);
		if (result.IsSuccess)
		{
			return filled(result.Value);
		}

		return result.ResultExceptionType is ResultExceptionType.NotFound or ResultExceptionType.Conflict or ResultExceptionType.AccessDenied
			? empty(result.Error.Code)
			: result.ForwardFailure<TodayView>();
	}
	#endregion
}
