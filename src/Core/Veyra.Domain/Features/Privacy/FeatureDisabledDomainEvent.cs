namespace Veyra.Domain.Features.Privacy;

using Pivot.Framework.Domain.DomainEvents;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says that a person switched a feature off.
/// </summary>
public sealed record FeatureDisabledDomainEvent : DomainEvent
{
	#region Properties
	/// <summary>
	/// Gets the account.
	/// </summary>
	public Guid AccountId { get; }

	/// <summary>
	/// Gets the feature.
	/// </summary>
	public VeyraFeature Feature { get; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="FeatureDisabledDomainEvent"/> class; the outbox reads the event back through it.
	/// </summary>
	/// <param name="id">The identifier of the event.</param>
	/// <param name="occurredOnUtc">When it happened.</param>
	/// <param name="accountId">The account.</param>
	/// <param name="feature">The feature.</param>
	public FeatureDisabledDomainEvent(Guid id, DateTime occurredOnUtc, Guid accountId, VeyraFeature feature)
		: base(id, occurredOnUtc)
	{
		AccountId = accountId;
		Feature = feature;
	}
	#endregion
}
