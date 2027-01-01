namespace Veyra.Domain.Features.Privacy;

using Pivot.Framework.Domain.DomainEvents;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says that a person withdrew consent for a purpose.
/// </summary>
public sealed record ConsentWithdrawnDomainEvent : DomainEvent
{
	#region Properties
	/// <summary>
	/// Gets the account.
	/// </summary>
	public Guid AccountId { get; }

	/// <summary>
	/// Gets the purpose.
	/// </summary>
	public ConsentPurpose Purpose { get; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ConsentWithdrawnDomainEvent"/> class; the outbox reads the event back through it.
	/// </summary>
	/// <param name="id">The identifier of the event.</param>
	/// <param name="occurredOnUtc">When it happened.</param>
	/// <param name="accountId">The account.</param>
	/// <param name="purpose">The purpose.</param>
	public ConsentWithdrawnDomainEvent(Guid id, DateTime occurredOnUtc, Guid accountId, ConsentPurpose purpose)
		: base(id, occurredOnUtc)
	{
		AccountId = accountId;
		Purpose = purpose;
	}
	#endregion
}
