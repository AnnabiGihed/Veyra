namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a price that staff checked, either new or as the replacement of an observation. All times are UTC.
/// </summary>
public sealed class PriceForm
{
	#region Properties
	/// <summary>
	/// Gets the replaced observation, or nothing for a new price.
	/// </summary>
	public Guid? ReplacesId { get; private init; }

	/// <summary>
	/// Gets or sets the barcode.
	/// </summary>
	public string Barcode { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the store, when the price holds in one store.
	/// </summary>
	public Guid? StoreId { get; set; }

	/// <summary>
	/// Gets or sets the chain, when the price holds in a zone.
	/// </summary>
	public Guid? ChainId { get; set; }

	/// <summary>
	/// Gets or sets the price zone.
	/// </summary>
	public string PriceZone { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the channel.
	/// </summary>
	public SalesChannel Channel { get; set; }

	/// <summary>
	/// Gets or sets the price in euro.
	/// </summary>
	public decimal? PriceEur { get; set; }

	/// <summary>
	/// Gets or sets when the price was seen, in UTC.
	/// </summary>
	public DateTime? ObservedAtUtc { get; set; }

	/// <summary>
	/// Gets or sets when the price was confirmed, in UTC.
	/// </summary>
	public DateTime? ConfirmedAtUtc { get; set; }

	/// <summary>
	/// Gets or sets the promotional price, or nothing without a promotion.
	/// </summary>
	public decimal? PromotionPriceEur { get; set; }

	/// <summary>
	/// Gets or sets the end of the promotion, in UTC.
	/// </summary>
	public DateTime? PromotionEndsAtUtc { get; set; }

	/// <summary>
	/// Gets or sets the packs that must be bought for the promotion.
	/// </summary>
	public int PromotionMinimumQuantity { get; set; } = 1;

	/// <summary>
	/// Gets or sets a value indicating whether the promotion needs a loyalty card.
	/// </summary>
	public bool PromotionNeedsLoyaltyCard { get; set; }

	/// <summary>
	/// Gets or sets where the proof is kept.
	/// </summary>
	public string ProofReference { get; set; } = string.Empty;
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form with an observation that is to be corrected.
	/// </summary>
	/// <param name="observation">The observation.</param>
	/// <returns>The form of the replacement.</returns>
	public static PriceForm Replacing(ObservationView observation)
	{
		ArgumentNullException.ThrowIfNull(observation);
		return new PriceForm
		{
			ReplacesId = observation.Id,
			Barcode = observation.Barcode,
			StoreId = observation.StoreId,
			ChainId = observation.ChainId,
			PriceZone = observation.PriceZone ?? string.Empty,
			Channel = observation.Channel,
			PriceEur = observation.PriceEur,
			ObservedAtUtc = observation.ObservedAtUtc.UtcDateTime,
			ConfirmedAtUtc = observation.ConfirmedAtUtc?.UtcDateTime,
			PromotionPriceEur = observation.Promotion?.PriceEur,
			PromotionEndsAtUtc = observation.Promotion?.EndsAtUtc?.UtcDateTime,
			PromotionMinimumQuantity = observation.Promotion?.MinimumQuantity ?? 1,
			PromotionNeedsLoyaltyCard = observation.Promotion?.NeedsLoyaltyCard ?? false,
			ProofReference = observation.ProofReference ?? string.Empty,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the request that records the price; the form check has required the time it was seen.
	/// </summary>
	/// <returns>The request.</returns>
	public SaveVerifiedPriceRequest ToRequest() => new(
		Barcode.Trim(),
		StoreId,
		FormText.Optional(PriceZone),
		ChainId,
		Channel,
		PriceEur.GetValueOrDefault(),
		Instant(ObservedAtUtc).GetValueOrDefault(),
		Instant(ConfirmedAtUtc),
		PromotionPriceEur is { } price
			? new Promotion(price, Instant(PromotionEndsAtUtc), PromotionMinimumQuantity, PromotionNeedsLoyaltyCard)
			: null,
		FormText.Optional(ProofReference));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads a typed time as UTC.
	/// </summary>
	/// <param name="time">The typed time.</param>
	/// <returns>The instant, or nothing.</returns>
	private static DateTimeOffset? Instant(DateTime? time) =>
		time is { } value ? new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Unspecified), TimeSpan.Zero) : null;
	#endregion
}
