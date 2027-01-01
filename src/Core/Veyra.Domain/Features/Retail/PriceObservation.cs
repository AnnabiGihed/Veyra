namespace Veyra.Domain.Features.Retail;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps one observed price. What was observed never changes; a correction adds a new observation.
/// </summary>
public sealed class PriceObservation : Entity<PriceObservationId>
{
	#region Properties
	/// <summary>
	/// Gets the barcode.
	/// </summary>
	public string Barcode { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the product, or nothing when the barcode was unknown.
	/// </summary>
	public ProductId? ProductId { get; private set; }

	/// <summary>
	/// Gets the store of a store price.
	/// </summary>
	public StoreId? StoreId { get; private set; }

	/// <summary>
	/// Gets the zone of a zone price.
	/// </summary>
	public string? PriceZone { get; private set; }

	/// <summary>
	/// Gets the retail chain of a zone price.
	/// </summary>
	public ChainId? ChainId { get; private set; }

	/// <summary>
	/// Gets the sales channel.
	/// </summary>
	public SalesChannel Channel { get; private set; }

	/// <summary>
	/// Gets the price of one pack.
	/// </summary>
	public decimal PriceEur { get; private set; }

	/// <summary>
	/// Gets the currency the source named.
	/// </summary>
	public string Currency { get; private set; } = string.Empty;

	/// <summary>
	/// Gets when the price was seen.
	/// </summary>
	public DateTimeOffset ObservedAtUtc { get; private set; }

	/// <summary>
	/// Gets when the price was confirmed.
	/// </summary>
	public DateTimeOffset? ConfirmedAtUtc { get; private set; }

	/// <summary>
	/// Gets when the observation entered the database.
	/// </summary>
	public DateTimeOffset ImportedAtUtc { get; private set; }

	/// <summary>
	/// Gets the source.
	/// </summary>
	public string Source { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the key at the source.
	/// </summary>
	public string SourceKey { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the promotion.
	/// </summary>
	public Promotion? Promotion { get; private set; }

	/// <summary>
	/// Gets the proof reference.
	/// </summary>
	public string? ProofReference { get; private set; }

	/// <summary>
	/// Gets the status.
	/// </summary>
	public ObservationStatus Status { get; private set; }

	/// <summary>
	/// Gets why the observation was held back.
	/// </summary>
	public QuarantineReason? QuarantineReason { get; private set; }

	/// <summary>
	/// Gets the observation that replaced this one.
	/// </summary>
	public PriceObservationId? ReplacedById { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PriceObservation"/> class for persistence.
	/// </summary>
	private PriceObservation()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PriceObservation"/> class.
	/// </summary>
	/// <param name="id">The identifier of the price observation.</param>
	private PriceObservation(PriceObservationId id)
		: base(id)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Keeps a reported price, accepted or held back.
	/// </summary>
	/// <param name="facts">The reported price.</param>
	/// <param name="reason">Why it is held back, or nothing.</param>
	/// <param name="now">The import time.</param>
	/// <returns>The observation.</returns>
	public static PriceObservation Record(PriceFacts facts, QuarantineReason? reason, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(facts);
		return new PriceObservation(PriceObservationId.New())
		{
			Barcode = facts.Barcode,
			ProductId = facts.ProductId,
			StoreId = facts.StoreId,
			PriceZone = facts.PriceZone,
			ChainId = facts.ChainId,
			Channel = facts.Channel,
			PriceEur = facts.PriceEur,
			Currency = facts.Currency,
			ObservedAtUtc = facts.ObservedAtUtc,
			ConfirmedAtUtc = facts.ConfirmedAtUtc,
			ImportedAtUtc = now,
			Source = facts.Source,
			SourceKey = facts.SourceKey,
			Promotion = facts.Promotion,
			ProofReference = facts.ProofReference,
			Status = reason is null ? ObservationStatus.Accepted : ObservationStatus.Quarantined,
			QuarantineReason = reason,
		};
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Marks the observation as corrected by another one.
	/// </summary>
	/// <param name="replacement">The correction.</param>
	/// <returns>Success, or <c>Retail.Price.Replaced</c> (conflict).</returns>
	public Result ReplaceWith(PriceObservationId replacement)
	{
		if (Status == ObservationStatus.Replaced)
		{
			return Result.Failure(RetailErrors.ObservationReplaced, ResultExceptionType.Conflict);
		}

		Status = ObservationStatus.Replaced;
		ReplacedById = replacement;
		return Result.Success();
	}

	/// <summary>
	/// Judges an observation that was held back only because its barcode was unknown, now that a product carries it.
	/// </summary>
	/// <param name="product">The product with the barcode.</param>
	/// <param name="lastAcceptedEur">The latest accepted price of the same product and place.</param>
	/// <param name="now">The current time.</param>
	public void Judge(ProductId product, decimal? lastAcceptedEur, DateTimeOffset now)
	{
		if (Status != ObservationStatus.Quarantined || QuarantineReason != Retail.QuarantineReason.UnknownBarcode)
		{
			return;
		}

		var facts = new PriceFacts(Barcode, product, StoreId, PriceZone, Channel, PriceEur, Currency, ObservedAtUtc, ConfirmedAtUtc, Source, SourceKey, Promotion, ProofReference)
		{
			ChainId = ChainId,
		};
		ProductId = product;
		QuarantineReason = QuarantineRules.Check(facts, lastAcceptedEur, now);
		Status = QuarantineReason is null ? ObservationStatus.Accepted : ObservationStatus.Quarantined;
	}
	#endregion
}
