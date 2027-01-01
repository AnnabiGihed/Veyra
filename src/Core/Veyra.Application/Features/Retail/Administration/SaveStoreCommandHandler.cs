namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SaveStoreCommand"/>.
/// </summary>
/// <param name="stores">The stores.</param>
/// <param name="audit">The record of staff changes.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveStoreCommandHandler(IStoreRepository stores, IAuditTrail audit, IUnitOfWork unitOfWork)
	: ICommandHandler<SaveStoreCommand, StoreView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<StoreView>> Handle(SaveStoreCommand request, CancellationToken cancellationToken)
	{
		var chains = await stores.ListChainsAsync(cancellationToken).ConfigureAwait(false);
		if (chains.All(chain => chain.Id.Value != request.Details.ChainId))
		{
			return Result.Failure<StoreView>(RetailErrors.ChainUnknown);
		}

		var saved = request.Id is { } id
			? await ChangeAsync(new StoreId(id), request, cancellationToken).ConfigureAwait(false)
			: Add(request.Details);
		if (saved.IsFailure)
		{
			return saved.ForwardFailure<StoreView>();
		}

		audit.Record(request.Id is null ? "retail.store.create" : "retail.store.update", nameof(Store), saved.Value.Id.Value);
		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? StoreView.From(saved.Value) : stored.ForwardFailure<StoreView>();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages a new store.
	/// </summary>
	/// <param name="details">The store.</param>
	/// <returns>The store, or the reason it was refused.</returns>
	private Result<Store> Add(StoreDetails details)
	{
		var created = Store.Create(details, null);
		if (created.IsSuccess)
		{
			stores.Add(created.Value);
		}

		return created;
	}

	/// <summary>
	/// Changes a store.
	/// </summary>
	/// <param name="id">The store.</param>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The store, or the reason it was refused.</returns>
	private async Task<Result<Store>> ChangeAsync(StoreId id, SaveStoreCommand request, CancellationToken cancellationToken)
	{
		var store = await stores.FindAsync(id, cancellationToken).ConfigureAwait(false);
		if (store is null)
		{
			return Result.Failure<Store>(RetailErrors.StoreNotFound, ResultExceptionType.NotFound);
		}

		if (request.ExpectedVersion != store.Version)
		{
			return Result.Failure<Store>(RetailErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var updated = store.Update(request.Details);
		return updated.IsSuccess ? store : updated.ForwardFailure<Store>();
	}
	#endregion
}
