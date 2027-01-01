namespace Veyra.Application.Features.Today;

using Veyra.Application.Features.FoodTracking.Day;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows food progress on Today.
/// </summary>
/// <param name="Day">The eating of the date.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayFood(DaySummaryView? Day, string? EmptyReason);
