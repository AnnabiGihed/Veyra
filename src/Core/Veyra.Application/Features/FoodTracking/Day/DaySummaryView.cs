namespace Veyra.Application.Features.FoodTracking.Day;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a day of eating against the confirmed target.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Entries">The entries.</param>
/// <param name="Total">The energy and nutrients eaten.</param>
/// <param name="TargetKcal">The energy target.</param>
/// <param name="TargetProteinGrams">The protein target.</param>
/// <param name="RemainingKcal">What is left of the energy target.</param>
/// <param name="RemainingProteinGrams">What is left of the protein target.</param>
/// <param name="Warnings">Codes of things to notice.</param>
/// <param name="IntakeBudgetExcludesActivity">Always true: burned energy is never added to the budget.</param>
/// <param name="IsTargetReviewed">Whether the numbers behind the target were approved, or null without a target.</param>
public sealed record DaySummaryView(
	DateOnly Date,
	IReadOnlyList<FoodEntryView> Entries,
	Nutrients Total,
	int? TargetKcal,
	int? TargetProteinGrams,
	int? RemainingKcal,
	int? RemainingProteinGrams,
	IReadOnlyList<string> Warnings,
	bool IntakeBudgetExcludesActivity,
	bool? IsTargetReviewed);
