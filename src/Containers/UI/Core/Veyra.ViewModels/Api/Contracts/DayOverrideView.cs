namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows what differs on one date.
/// </summary>
/// <param name="Date">The day the exception applies to.</param>
/// <param name="Kind">What differs.</param>
/// <param name="StartTime">The start of work.</param>
/// <param name="ExtraCommuteMinutes">Additional travel time that day, in minutes.</param>
public sealed record DayOverrideView(
	DateOnly Date,
	DayOverrideKind Kind,
	TimeOnly? StartTime,
	int ExtraCommuteMinutes);
