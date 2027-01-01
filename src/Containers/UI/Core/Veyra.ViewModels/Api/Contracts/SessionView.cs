namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A done activity as the apps see it. The energy is informative and never part of the intake budget.
/// </summary>
/// <param name="Id">The identifier of the done activity session.</param>
/// <param name="Date">The local date.</param>
/// <param name="Kind">The sport or movement done.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="StartedAtUtc">When the session began.</param>
/// <param name="Source">Whether it was typed in or imported from a device.</param>
/// <param name="PlanId">The slot it fulfils.</param>
/// <param name="EstimatedKcal">The estimate, only under a usable policy.</param>
/// <param name="IsIncludedInIntakeBudget">Always false.</param>
/// <param name="PolicyVersion">The policy of the estimate.</param>
/// <param name="IsReviewed">Whether it was approved.</param>
/// <param name="Exercises">The gym exercises; a copy saved by an earlier version has none.</param>
public sealed record SessionView(
	Guid Id,
	DateOnly Date,
	ActivityKind Kind,
	int Minutes,
	DateTimeOffset StartedAtUtc,
	MeasurementSource Source,
	Guid? PlanId,
	int? EstimatedKcal,
	bool IsIncludedInIntakeBudget,
	string? PolicyVersion,
	bool? IsReviewed,
	IReadOnlyList<DoneExercise>? Exercises = null);
