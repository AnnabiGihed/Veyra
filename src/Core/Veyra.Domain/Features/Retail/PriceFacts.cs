namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds what a source reported about one price.
/// </summary>
/// <param name="Barcode">The barcode.</param>
/// <param name="ProductId">The matching product, or nothing when the barcode is unknown.</param>
/// <param name="StoreId">The store, or nothing for a zone price.</param>
/// <param name="PriceZone">The zone, or nothing for a store price.</param>
/// <param name="Channel">The sales channel.</param>
/// <param name="PriceEur">The price of one pack.</param>
/// <param name="Currency">The currency code of the source.</param>
/// <param name="ObservedAtUtc">When the price was seen.</param>
/// <param name="ConfirmedAtUtc">When the price was explicitly confirmed.</param>
/// <param name="Source">The source.</param>
/// <param name="SourceKey">The key of the observation at the source.</param>
/// <param name="Promotion">The reduced price, when there is one.</param>
/// <param name="ProofReference">The reference of the proof.</param>
public sealed record PriceFacts(
	string Barcode,
	ProductId? ProductId,
	StoreId? StoreId,
	string? PriceZone,
	SalesChannel Channel,
	decimal PriceEur,
	string Currency,
	DateTimeOffset ObservedAtUtc,
	DateTimeOffset? ConfirmedAtUtc,
	string Source,
	string SourceKey,
	Promotion? Promotion,
	string? ProofReference)
{
	#region Constants
	/// <summary>
	/// The most characters of a barcode kept with a price.
	/// </summary>
	public const int MaximumBarcodeLength = 32;

	/// <summary>
	/// The longest currency code kept.
	/// </summary>
	public const int MaximumCurrencyLength = 8;

	/// <summary>
	/// The most characters of the key a source gives to a price.
	/// </summary>
	public const int MaximumKeyLength = 120;

	/// <summary>
	/// The most characters of the reference to the proof of a price.
	/// </summary>
	public const int MaximumProofLength = 200;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the retail chain of a zone price; nothing for a store price, whose store already belongs to one.
	/// </summary>
	public ChainId? ChainId { get; init; }
	#endregion
}
