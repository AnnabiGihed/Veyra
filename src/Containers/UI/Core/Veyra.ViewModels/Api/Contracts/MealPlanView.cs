namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one revision of a week.
/// </summary>
/// <param name="Id">The revision identifier.</param>
/// <param name="Monday">The first day.</param>
/// <param name="Revision">The revision number.</param>
/// <param name="Version">The version to send with a confirmation.</param>
/// <param name="Status">Where it stands.</param>
/// <param name="PolicyVersion">The health policy used.</param>
/// <param name="IsReviewed">Whether that policy was reviewed.</param>
/// <param name="Slots">The meals.</param>
/// <param name="BatchSessions">The cooking done ahead.</param>
/// <param name="EstimatedCostEur">The estimated cost, null while prices are unknown.</param>
/// <param name="WeeklyBudgetEur">What the week is expected to cost against the budget, or <see langword="null"/>.</param>
public sealed record MealPlanView(
	Guid Id,
	DateOnly Monday,
	int Revision,
	int Version,
	MealPlanStatus Status,
	string PolicyVersion,
	bool IsReviewed,
	IReadOnlyList<MealSlotView> Slots,
	IReadOnlyList<BatchSession> BatchSessions,
	decimal? EstimatedCostEur,
	decimal? WeeklyBudgetEur);
