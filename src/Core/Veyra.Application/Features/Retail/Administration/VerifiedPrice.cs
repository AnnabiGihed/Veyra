namespace Veyra.Application.Features.Retail.Administration;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a price a moderator checked on a receipt or a shelf.
/// </summary>
/// <param name="Barcode">The barcode of a known product.</param>
/// <param name="StoreId">The store, or nothing for a zone price.</param>
/// <param name="PriceZone">The zone, or nothing for a store price.</param>
/// <param name="ChainId">The retail chain of a zone price.</param>
/// <param name="Channel">The sales channel.</param>
/// <param name="PriceEur">The price of one pack.</param>
/// <param name="ObservedAtUtc">When the price was seen.</param>
/// <param name="ConfirmedAtUtc">When the price was explicitly confirmed.</param>
/// <param name="Promotion">The reduced price.</param>
/// <param name="ProofReference">The reference of the proof.</param>
public sealed record VerifiedPrice(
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
