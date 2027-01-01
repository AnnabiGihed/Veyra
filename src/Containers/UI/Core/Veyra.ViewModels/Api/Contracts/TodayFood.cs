namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows food progress on Today.
/// </summary>
/// <param name="Day">The food eaten today against the target.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayFood(
	DaySummaryView? Day,
	string? EmptyReason);
