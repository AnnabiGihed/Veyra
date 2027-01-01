namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the usual work of one weekday.
/// </summary>
/// <param name="Day">The weekday.</param>
/// <param name="Location">Where the person works.</param>
/// <param name="Start">The local start of work.</param>
/// <param name="End">The local end of work.</param>
public sealed record WorkDayRequest(
	DayOfWeek Day,
	WorkLocation Location,
	TimeOnly? Start,
	TimeOnly? End);
