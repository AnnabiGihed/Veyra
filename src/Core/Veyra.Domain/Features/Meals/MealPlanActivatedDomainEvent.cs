namespace Veyra.Domain.Features.Meals;

using Pivot.Framework.Domain.DomainEvents;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says that a revision of the meals of a week came into force.
/// </summary>
public sealed record MealPlanActivatedDomainEvent : DomainEvent
{
	#region Properties
	/// <summary>
	/// Gets the account.
	/// </summary>
	public Guid AccountId { get; }

	/// <summary>
	/// Gets the revision.
	/// </summary>
	public Guid PlanId { get; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="MealPlanActivatedDomainEvent"/> class; the outbox reads the event back through it.
	/// </summary>
	/// <param name="id">The identifier of the event.</param>
	/// <param name="occurredOnUtc">When it happened.</param>
	/// <param name="accountId">The account.</param>
	/// <param name="planId">The revision.</param>
	public MealPlanActivatedDomainEvent(Guid id, DateTime occurredOnUtc, Guid accountId, Guid planId)
		: base(id, occurredOnUtc)
	{
		AccountId = accountId;
		PlanId = planId;
	}
	#endregion
}
