namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows water on Today.
/// </summary>
/// <param name="Day">The water drunk today against the target.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayHydration(
	HydrationDayView? Day,
	string? EmptyReason);
