namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what differs on a date.
/// </summary>
/// <param name="Kind">What differs.</param>
/// <param name="StartTime">The start of work.</param>
/// <param name="ExtraCommuteMinutes">The extra commute of a disruption.</param>
public sealed record DayOverrideRequest(
	DayOverrideKind Kind,
	TimeOnly? StartTime,
	int? ExtraCommuteMinutes);
