namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes the usual work of one weekday.
/// </summary>
/// <param name="Day">The weekday.</param>
/// <param name="Location">Where the person works.</param>
/// <param name="Start">The local start of work; required unless the location is WorkLocation.None.</param>
/// <param name="End">The local end of work on the same day; required unless the location is WorkLocation.None.</param>
public sealed record WorkHours(
	DayOfWeek Day,
	WorkLocation Location,
	TimeOnly? Start,
	TimeOnly? End);
