namespace Veyra.Application.Features.Today;

using Veyra.Application.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows water on Today.
/// </summary>
/// <param name="Day">The water of the date.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayHydration(HydrationDayView? Day, string? EmptyReason);
