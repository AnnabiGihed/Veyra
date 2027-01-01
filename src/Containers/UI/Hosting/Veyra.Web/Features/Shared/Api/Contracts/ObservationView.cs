namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries an observed price.
/// </summary>
/// <param name="Id">The identifier of the price observation.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="ProductId">The matched product.</param>
/// <param name="StoreId">The store.</param>
/// <param name="ChainId">The chain of a zone price.</param>
/// <param name="PriceZone">The price zone.</param>
/// <param name="Channel">The channel.</param>
/// <param name="PriceEur">The price in euro.</param>
/// <param name="ObservedAtUtc">When the price was seen.</param>
/// <param name="ConfirmedAtUtc">When the price was last confirmed.</param>
/// <param name="ImportedAtUtc">When the price was stored.</param>
/// <param name="Source">The source.</param>
/// <param name="Promotion">The promotion.</param>
/// <param name="ProofReference">Where the proof is kept.</param>
/// <param name="Status">The state.</param>
/// <param name="QuarantineReason">Why it is held back.</param>
/// <param name="ReplacedById">The observation that replaced it.</param>
public sealed record ObservationView(
	Guid Id,
	string Barcode,
	Guid? ProductId,
	Guid? StoreId,
	Guid? ChainId,
	string? PriceZone,
	SalesChannel Channel,
	decimal PriceEur,
	DateTimeOffset ObservedAtUtc,
	DateTimeOffset? ConfirmedAtUtc,
	DateTimeOffset ImportedAtUtc,
	string Source,
	Promotion? Promotion,
	string? ProofReference,
	ObservationStatus Status,
	QuarantineReason? QuarantineReason,
	Guid? ReplacedById);
