namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A weekly slot as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the weekly activity slot.</param>
/// <param name="Slot">The slot.</param>
/// <param name="Version">The version for the next change.</param>
/// <param name="RescheduledFrom">The day of the occurrence moved last.</param>
/// <param name="RescheduledTo">The day it was moved to.</param>
public sealed record ActivityPlanView(
	Guid Id,
	ActivitySlot Slot,
	int Version,
	DateOnly? RescheduledFrom,
	DateOnly? RescheduledTo)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a slot.
	/// </summary>
	/// <param name="plan">The slot.</param>
	/// <returns>The view.</returns>
	public static ActivityPlanView From(ActivityPlan plan) => new(plan.Id.Value, plan.ToSlot(), plan.Version, plan.RescheduledFrom, plan.RescheduledTo);
	#endregion
}
