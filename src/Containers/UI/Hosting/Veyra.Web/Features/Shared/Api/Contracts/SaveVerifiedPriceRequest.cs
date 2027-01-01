namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a price that staff checked.
/// </summary>
/// <param name="Barcode">The barcode.</param>
/// <param name="StoreId">The store.</param>
/// <param name="PriceZone">The price zone.</param>
/// <param name="ChainId">The chain of a zone price.</param>
/// <param name="Channel">The channel.</param>
/// <param name="PriceEur">The price in euro.</param>
/// <param name="ObservedAtUtc">When the price was seen.</param>
/// <param name="ConfirmedAtUtc">When the price was confirmed.</param>
/// <param name="Promotion">The promotion.</param>
/// <param name="ProofReference">Where the proof is kept.</param>
public sealed record SaveVerifiedPriceRequest(
	string Barcode,
	Guid? StoreId,
	string? PriceZone,
	Guid? ChainId,
	SalesChannel Channel,
	decimal PriceEur,
	DateTimeOffset ObservedAtUtc,
	DateTimeOffset? ConfirmedAtUtc,
	Promotion? Promotion,
	string? ProofReference);
