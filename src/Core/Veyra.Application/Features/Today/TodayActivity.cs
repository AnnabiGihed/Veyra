namespace Veyra.Application.Features.Today;

using Veyra.Application.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows activity on Today.
/// </summary>
/// <param name="Day">The activity of the date.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayActivity(ActivityDayView? Day, string? EmptyReason);
