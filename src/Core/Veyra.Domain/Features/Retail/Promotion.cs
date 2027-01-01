namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a reduced price and the conditions for it.
/// </summary>
/// <param name="PriceEur">The reduced price per pack.</param>
/// <param name="EndsAtUtc">When the promotion ends; unknown when empty.</param>
/// <param name="MinimumQuantity">The number of packs to buy.</param>
/// <param name="NeedsLoyaltyCard">Whether a loyalty card is required.</param>
public sealed record Promotion(decimal PriceEur, DateTimeOffset? EndsAtUtc, int MinimumQuantity, bool NeedsLoyaltyCard)
{
	#region Constants
	/// <summary>
	/// The most packs a promotion can ask for.
	/// </summary>
	public const int MaximumMinimumQuantity = 100;

	/// <summary>
	/// The decimals of a euro amount.
	/// </summary>
	private const int PriceDecimals = 2;
	#endregion

	#region Public Methods
	/// <summary>
	/// Checks that the promotion can be true next to its shelf price.
	/// </summary>
	/// <param name="shelfPriceEur">The price without the promotion.</param>
	/// <param name="startsAtUtc">When the price was seen.</param>
	/// <returns>Whether it is cheaper than the shelf price, in whole cents, for a sensible number of packs and not already over.</returns>
	public bool IsConsistentWith(decimal shelfPriceEur, DateTimeOffset startsAtUtc) =>
		PriceEur > 0 && PriceEur < shelfPriceEur && decimal.Round(PriceEur, PriceDecimals) == PriceEur
		&& MinimumQuantity is >= 1 and <= MaximumMinimumQuantity
		&& !(EndsAtUtc < startsAtUtc);

	/// <summary>
	/// Checks whether the reduced price can be counted on. A loyalty condition is never assumed to be met.
	/// </summary>
	/// <param name="packs">The number of packs bought.</param>
	/// <param name="now">The current time.</param>
	/// <returns><see langword="true"/> when the promotion applies.</returns>
	public bool AppliesTo(int packs, DateTimeOffset now) => !NeedsLoyaltyCard && packs >= MinimumQuantity && !(EndsAtUtc < now);
	#endregion
}
