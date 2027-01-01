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
/// Purpose     : Handles <see cref="SaveVerifiedPriceCommand"/>.
/// </summary>
/// <param name="observations">The observations.</param>
/// <param name="products">The products.</param>
/// <param name="stores">The stores.</param>
/// <param name="audit">The record of staff changes.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SaveVerifiedPriceCommandHandler(
	IPriceObservationRepository observations,
	IProductRepository products,
	IStoreRepository stores,
	IAuditTrail audit,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<SaveVerifiedPriceCommand, ObservationView>
{
	#region Constants
	/// <summary>
	/// The source name of checked prices, which needs no grant.
	/// </summary>
	public const string SourceName = "admin-verified";
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ObservationView>> Handle(SaveVerifiedPriceCommand request, CancellationToken cancellationToken)
	{
		var created = await RecordAsync(request.Price, cancellationToken).ConfigureAwait(false);
		if (created.IsFailure)
		{
			return created.ForwardFailure<ObservationView>();
		}

		var observation = created.Value;
		if (request.ReplacedId is { } replacedId)
		{
			var replaced = await ReplaceAsync(new PriceObservationId(replacedId), observation.Id, cancellationToken).ConfigureAwait(false);
			if (replaced.IsFailure)
			{
				return replaced.ForwardFailure<ObservationView>();
			}
		}

		observations.Add(observation);
		audit.Record(request.ReplacedId is null ? "retail.price.add" : "retail.price.replace", nameof(PriceObservation), observation.Id.Value);
		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? ObservationView.From(observation) : stored.ForwardFailure<ObservationView>();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the observation of a checked price.
	/// </summary>
	/// <param name="price">The price.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The observation, or <c>Retail.Price.Invalid</c>.</returns>
	private async Task<Result<PriceObservation>> RecordAsync(VerifiedPrice price, CancellationToken cancellationToken)
	{
		var product = await products.FindByBarcodeAsync(price.Barcode, cancellationToken).ConfigureAwait(false);
		var now = clock.GetUtcNow();
		if (product is null || !IsUsable(price, now))
		{
			return Result.Failure<PriceObservation>(RetailErrors.ObservationInvalid);
		}

		if (price.StoreId is null
			&& !(await stores.ListChainsAsync(cancellationToken).ConfigureAwait(false)).Any(chain => chain.Id.Value == price.ChainId))
		{
			return Result.Failure<PriceObservation>(RetailErrors.ObservationInvalid);
		}

		if (price.StoreId is { } storeId
			&& await stores.FindAsync(new StoreId(storeId), cancellationToken).ConfigureAwait(false) is null)
		{
			return Result.Failure<PriceObservation>(RetailErrors.StoreNotFound, ResultExceptionType.NotFound);
		}

		var facts = new PriceFacts(
			price.Barcode,
			product.Id,
			price.StoreId is { } store ? new StoreId(store) : null,
			price.PriceZone,
			price.Channel,
			price.PriceEur,
			QuarantineRules.Euro,
			price.ObservedAtUtc,
			price.ConfirmedAtUtc,
			SourceName,
			Guid.CreateVersion7().ToString("N"),
			price.Promotion,
			price.ProofReference)
		{
			ChainId = price.StoreId is null && price.ChainId is { } chain ? new ChainId(chain) : null,
		};
		return PriceObservation.Record(facts, null, now);
	}

	/// <summary>
	/// Checks the values of a checked price.
	/// </summary>
	/// <param name="price">The price.</param>
	/// <param name="now">The current time.</param>
	/// <returns><see langword="true"/> when the price can be kept.</returns>
	private static bool IsUsable(VerifiedPrice price, DateTimeOffset now) =>
		(price.StoreId is null) != string.IsNullOrWhiteSpace(price.PriceZone)
		&& !(price.PriceZone?.Length > StoreDetails.MaximumZoneLength)
		&& price.PriceEur is > 0 and <= QuarantineRules.MaximumPriceEur
		&& price.Promotion?.IsConsistentWith(price.PriceEur, price.ObservedAtUtc) != false
		&& Enum.IsDefined(price.Channel)
		&& price.ObservedAtUtc <= now
		&& !(price.ConfirmedAtUtc > now)
		&& !(price.ProofReference?.Length > PriceFacts.MaximumProofLength);

	/// <summary>
	/// Marks the corrected observation.
	/// </summary>
	/// <param name="id">The corrected observation.</param>
	/// <param name="replacement">The correction.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success, or the reason.</returns>
	private async Task<Result> ReplaceAsync(PriceObservationId id, PriceObservationId replacement, CancellationToken cancellationToken)
	{
		var replaced = await observations.FindAsync(id, cancellationToken).ConfigureAwait(false);
		return replaced is null
			? Result.Failure(RetailErrors.ObservationNotFound, ResultExceptionType.NotFound)
			: replaced.ReplaceWith(replacement);
	}
	#endregion
}
