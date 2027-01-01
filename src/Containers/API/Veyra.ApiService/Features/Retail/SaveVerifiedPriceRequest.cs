namespace Veyra.ApiService.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a checked price.
/// </summary>
public sealed record SaveVerifiedPriceRequest
{
	#region Properties
	/// <summary>
	/// Gets the barcode of a known product.
	/// </summary>
	public required string Barcode { get; init; }

	/// <summary>
	/// Gets the store of a store price.
	/// </summary>
	public Guid? StoreId { get; init; }

	/// <summary>
	/// Gets the zone of a zone price.
	/// </summary>
	public string? PriceZone { get; init; }

	/// <summary>
	/// Gets the retail chain, required with a zone.
	/// </summary>
	public Guid? ChainId { get; init; }

	/// <summary>
	/// Gets the sales channel.
	/// </summary>
	public required SalesChannel Channel { get; init; }

	/// <summary>
	/// Gets the price of one pack.
	/// </summary>
	public required decimal PriceEur { get; init; }

	/// <summary>
	/// Gets when the price was seen.
	/// </summary>
	public required DateTimeOffset ObservedAtUtc { get; init; }

	/// <summary>
	/// Gets when the price was confirmed.
	/// </summary>
	public DateTimeOffset? ConfirmedAtUtc { get; init; }

	/// <summary>
	/// Gets the reduced price.
	/// </summary>
	public Promotion? Promotion { get; init; }

	/// <summary>
	/// Gets the reference of the proof.
	/// </summary>
	public string? ProofReference { get; init; }
	#endregion
}
