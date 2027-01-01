namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a temporary price.
/// </summary>
/// <param name="PriceEur">The price in euro.</param>
/// <param name="EndsAtUtc">The end of the promotion.</param>
/// <param name="MinimumQuantity">The packs that must be bought.</param>
/// <param name="NeedsLoyaltyCard">Whether a loyalty card is needed.</param>
public sealed record Promotion(
	decimal PriceEur,
	DateTimeOffset? EndsAtUtc,
	int MinimumQuantity,
	bool NeedsLoyaltyCard);
