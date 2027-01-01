namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows activity on Today.
/// </summary>
/// <param name="Day">The activity planned and done today.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayActivity(
	ActivityDayView? Day,
	string? EmptyReason);
