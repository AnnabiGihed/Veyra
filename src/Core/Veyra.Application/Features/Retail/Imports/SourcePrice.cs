namespace Veyra.Application.Features.Retail.Imports;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a price as a source reports it.
/// </summary>
/// <param name="SourceKey">The key of the observation at the source.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="Store">The store.</param>
/// <param name="Channel">The sales channel.</param>
/// <param name="PriceEur">The price of one pack.</param>
/// <param name="Currency">The currency code.</param>
/// <param name="ObservedAtUtc">When the price was seen.</param>
/// <param name="Promotion">The reduced price, when there is one.</param>
/// <param name="ProofReference">The reference of the proof.</param>
public sealed record SourcePrice(
	string SourceKey,
	string Barcode,
	SourceStore Store,
	SalesChannel Channel,
	decimal PriceEur,
	string Currency,
	DateTimeOffset ObservedAtUtc,
	Promotion? Promotion,
	string? ProofReference);
