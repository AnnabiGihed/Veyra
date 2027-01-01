namespace Veyra.Application.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows what differs on one date.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="Kind">What differs.</param>
/// <param name="StartTime">The start of work.</param>
/// <param name="ExtraCommuteMinutes">The extra commute.</param>
public sealed record DayOverrideView(
	DateOnly Date,
	DayOverrideKind Kind,
	TimeOnly? StartTime,
	int ExtraCommuteMinutes)
{
	#region Factory Methods
	/// <summary>
	/// Describes an override.
	/// </summary>
	/// <param name="change">The record to describe.</param>
	/// <returns>The view.</returns>
	public static DayOverrideView From(DayOverride change) => new(change.Date, change.Kind, change.StartTime, change.ExtraCommuteMinutes);
	#endregion
}
