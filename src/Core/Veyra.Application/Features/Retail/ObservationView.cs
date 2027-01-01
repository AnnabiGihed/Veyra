namespace Veyra.Application.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a price observation to staff.
/// </summary>
/// <param name="Id">The observation.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="ProductId">The product.</param>
/// <param name="StoreId">The store.</param>
/// <param name="ChainId">The chain of a zone price.</param>
/// <param name="PriceZone">The zone.</param>
/// <param name="Channel">The channel.</param>
/// <param name="PriceEur">The price of one pack.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ObservedAtUtc">When it was seen.</param>
/// <param name="ConfirmedAtUtc">When it was confirmed.</param>
/// <param name="ImportedAtUtc">When it was stored.</param>
/// <param name="Source">The source.</param>
/// <param name="Promotion">The reduced price.</param>
/// <param name="ProofReference">The reference of the proof.</param>
/// <param name="Status">The status.</param>
/// <param name="QuarantineReason">Why it was held back.</param>
/// <param name="ReplacedById">The correction.</param>
public sealed record ObservationView(
	Guid Id,
	string Barcode,
	Guid? ProductId,
	Guid? StoreId,
	Guid? ChainId,
	string? PriceZone,
	SalesChannel Channel,
	decimal PriceEur,
	string Currency,
	DateTimeOffset ObservedAtUtc,
	DateTimeOffset? ConfirmedAtUtc,
	DateTimeOffset ImportedAtUtc,
	string Source,
	Promotion? Promotion,
	string? ProofReference,
	ObservationStatus Status,
	QuarantineReason? QuarantineReason,
	Guid? ReplacedById)
{
	#region Factory Methods
	/// <summary>
	/// Shows an observation.
	/// </summary>
	/// <param name="observation">The observation.</param>
	/// <returns>The view.</returns>
	public static ObservationView From(PriceObservation observation)
	{
		ArgumentNullException.ThrowIfNull(observation);
		return new(
			observation.Id.Value,
			observation.Barcode,
			observation.ProductId?.Value,
			observation.StoreId?.Value,
			observation.ChainId?.Value,
			observation.PriceZone,
			observation.Channel,
			observation.PriceEur,
			observation.Currency,
			observation.ObservedAtUtc,
			observation.ConfirmedAtUtc,
			observation.ImportedAtUtc,
			observation.Source,
			observation.Promotion,
			observation.ProofReference,
			observation.Status,
			observation.QuarantineReason,
			observation.ReplacedById?.Value);
	}
	#endregion
}
