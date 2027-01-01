namespace Veyra.Domain.Tests.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies which reported prices are held back.
/// </summary>
public sealed class QuarantineRulesTests
{
	#region Static Instances
	/// <summary>
	/// The moment of the checks.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);
	#endregion

	#region Tests
	/// <summary>
	/// A plausible price of a known product passes.
	/// </summary>
	[Fact]
	public void Check_PlausiblePrice_Passes()
	{
		Assert.Null(QuarantineRules.Check(Facts(2m), 1.8m, Now));
	}

	/// <summary>
	/// An impossible or suspicious price is held back with its reason.
	/// </summary>
	/// <param name="price">The price.</param>
	/// <param name="currency">The currency.</param>
	/// <param name="ageInDays">The age.</param>
	/// <param name="isKnown">Whether the product is known.</param>
	/// <param name="expected">The reason.</param>
	[Theory]
	[InlineData(0, "EUR", 0, true, QuarantineReason.PriceOutOfRange)]
	[InlineData(500.01, "EUR", 0, true, QuarantineReason.PriceOutOfRange)]
	[InlineData(2, "USD", 0, true, QuarantineReason.CurrencyNotEuro)]
	[InlineData(2, "EUR", 0, false, QuarantineReason.UnknownBarcode)]
	[InlineData(2, "EUR", -1, true, QuarantineReason.ObservedInFuture)]
	[InlineData(2, "EUR", 31, true, QuarantineReason.TooOld)]
	[InlineData(3.21, "EUR", 0, true, QuarantineReason.PriceJump)]
	public void Check_BadPrice_GivesTheReason(double price, string currency, int ageInDays, bool isKnown, QuarantineReason expected)
	{
		var facts = Facts((decimal)price, currency, ageInDays, isKnown);

		Assert.Equal(expected, QuarantineRules.Check(facts, 2m, Now));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the facts of a price.
	/// </summary>
	/// <param name="price">The price.</param>
	/// <param name="currency">The currency.</param>
	/// <param name="ageInDays">The age in days.</param>
	/// <param name="isKnown">Whether the product is known.</param>
	/// <returns>The facts.</returns>
	private static PriceFacts Facts(decimal price, string currency = "EUR", int ageInDays = 0, bool isKnown = true) => new(
		"5400000000000",
		isKnown ? ProductId.New() : null,
		StoreId.New(),
		null,
		SalesChannel.Shelf,
		price,
		currency,
		Now.AddDays(-ageInDays),
		null,
		"test",
		"key",
		null,
		null);
	#endregion
}
