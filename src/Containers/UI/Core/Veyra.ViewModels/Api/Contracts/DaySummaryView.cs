namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a day of eating against the confirmed target.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Entries">The foods logged that day.</param>
/// <param name="Total">The energy and nutrients eaten.</param>
/// <param name="TargetKcal">The energy target.</param>
/// <param name="TargetProteinGrams">The protein to reach in grams, or <see langword="null"/> without a target.</param>
/// <param name="RemainingKcal">What is left of the energy target.</param>
/// <param name="RemainingProteinGrams">What is left of the protein target.</param>
/// <param name="Warnings">Codes of things to notice.</param>
/// <param name="IntakeBudgetExcludesActivity">Always true: burned energy is never added to the budget.</param>
/// <param name="IsTargetReviewed">Whether a professional approved the numbers behind the target; null without a target or from an older server.</param>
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
	bool? IsTargetReviewed = null);
