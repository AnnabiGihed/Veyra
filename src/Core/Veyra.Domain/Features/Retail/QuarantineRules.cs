namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides whether a reported price can be used.
/// </summary>
public static class QuarantineRules
{
	#region Constants
	/// <summary>
	/// The currency prices are kept in.
	/// </summary>
	public const string Euro = "EUR";

	/// <summary>
	/// The highest believable price of one pack.
	/// </summary>
	public const decimal MaximumPriceEur = 500m;

	/// <summary>
	/// The age in days beyond which a new observation is quarantined as too old.
	/// </summary>
	public const int MaximumAgeDays = 30;

	/// <summary>
	/// The share of the last accepted price a new price may differ by before it is quarantined (0.6 is 60 percent).
	/// </summary>
	private const decimal MaximumRelativeChange = 0.6m;
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the first reason to hold an observation back.
	/// </summary>
	/// <param name="facts">The reported price.</param>
	/// <param name="lastAcceptedEur">The last accepted price of the same product, place and channel.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The reason, or nothing when the price is usable.</returns>
	public static QuarantineReason? Check(PriceFacts facts, decimal? lastAcceptedEur, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(facts);
		if (facts.PriceEur is <= 0 or > MaximumPriceEur)
		{
			return QuarantineReason.PriceOutOfRange;
		}

		if (!string.Equals(facts.Currency, Euro, StringComparison.Ordinal))
		{
			return QuarantineReason.CurrencyNotEuro;
		}

		if (facts.Promotion is { } promotion && !promotion.IsConsistentWith(facts.PriceEur, facts.ObservedAtUtc))
		{
			return QuarantineReason.InvalidPromotion;
		}

		if (facts.ProductId is null)
		{
			return QuarantineReason.UnknownBarcode;
		}

		return CheckMoment(facts.ObservedAtUtc, now) ?? CheckChange(facts.PriceEur, lastAcceptedEur);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the observation time.
	/// </summary>
	/// <param name="observedAtUtc">The observation time.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The reason, or nothing.</returns>
	private static QuarantineReason? CheckMoment(DateTimeOffset observedAtUtc, DateTimeOffset now)
	{
		if (observedAtUtc > now)
		{
			return QuarantineReason.ObservedInFuture;
		}

		return now - observedAtUtc > TimeSpan.FromDays(MaximumAgeDays) ? QuarantineReason.TooOld : null;
	}

	/// <summary>
	/// Checks the change against the last accepted price.
	/// </summary>
	/// <param name="priceEur">The reported price.</param>
	/// <param name="lastAcceptedEur">The last accepted price.</param>
	/// <returns>The reason, or nothing.</returns>
	private static QuarantineReason? CheckChange(decimal priceEur, decimal? lastAcceptedEur) =>
		lastAcceptedEur is > 0 && Math.Abs(priceEur - lastAcceptedEur.Value) / lastAcceptedEur.Value > MaximumRelativeChange
			? QuarantineReason.PriceJump
			: null;
	#endregion
}
