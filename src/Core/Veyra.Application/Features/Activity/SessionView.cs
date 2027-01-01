namespace Veyra.Application.Features.Activity;

using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A done activity as the apps see it. The energy is informative and never part of the intake budget.
/// </summary>
/// <param name="Id">The identifier of the done activity session.</param>
/// <param name="Date">The local date.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="StartedAtUtc">The start.</param>
/// <param name="Source">The source.</param>
/// <param name="PlanId">The slot it fulfils.</param>
/// <param name="EstimatedKcal">The estimate, only under a usable policy.</param>
/// <param name="IsIncludedInIntakeBudget">Always false.</param>
/// <param name="PolicyVersion">The policy of the estimate.</param>
/// <param name="IsReviewed">Whether it was approved.</param>
/// <param name="Exercises">The exercises done in the gym; empty for any other activity.</param>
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
	IReadOnlyList<DoneExercise> Exercises)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a session.
	/// </summary>
	/// <param name="session">The session.</param>
	/// <param name="policy">The usable policy, or null to hide the estimate.</param>
	/// <returns>The view.</returns>
	public static SessionView From(ActivitySession session, ApplicablePolicy? policy)
	{
		ArgumentNullException.ThrowIfNull(session);
		var estimate = policy is null ? null : session.EstimatedKcal;
		return new(
			session.Id.Value,
			session.Date,
			session.Kind,
			session.Minutes,
			session.StartedAtUtc,
			session.Source,
			session.PlanId,
			estimate,
			false,
			estimate is null ? null : policy?.Policy.Version,
			estimate is null ? null : policy?.IsReviewed,
			session.Exercises);
	}
	#endregion
}
