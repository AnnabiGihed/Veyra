namespace Veyra.Application.Features.Notifications.Events;

using Pivot.Framework.Application.DomainEventHandler;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends a sync hint when <see cref="FeatureDisabledDomainEvent"/> is delivered.
/// </summary>
/// <param name="dispatcher">Sends and records the hints.</param>
public sealed class SyncHintOnFeatureDisabledHandler(SyncHintDispatcher dispatcher) : DomainEventHandlerBase<FeatureDisabledDomainEvent>
{
	#region Public Methods
	/// <inheritdoc />
	public override async Task<Result> HandleWithResultAsync(FeatureDisabledDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(domainEvent);
		await dispatcher.DispatchAsync(domainEvent.Id, new AccountId(domainEvent.AccountId), cancellationToken).ConfigureAwait(false);
		return Result.Success();
	}
	#endregion
}
