namespace Veyra.Domain.Tests.Features.Retail;

using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the comparison of baskets between stores.
/// </summary>
public sealed class BasketComparerTests
{
	#region Static Instances
	/// <summary>
	/// The moment of the checks.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// The ingredient identifier used for rice.
	/// </summary>
	private static readonly Guid Rice = new("10000000-0000-0000-0000-000000000001");

	/// <summary>
	/// The ingredient identifier used for milk.
	/// </summary>
	private static readonly Guid Milk = new("10000000-0000-0000-0000-000000000002");

	/// <summary>
	/// Two packs of rice and one of milk are needed.
	/// </summary>
	private static readonly BasketLine[] Lines =
	[
		new(Guid.CreateVersion7(), Rice, 900, QuantityUnit.Gram, null),
		new(Guid.CreateVersion7(), Milk, 500, QuantityUnit.Gram, null),
	];
	#endregion

	#region Tests
	/// <summary>
	/// Packs are rounded up, and only stores with every line current are ranked.
	/// </summary>
	[Fact]
	public void Compare_PartialStore_IsNotRanked()
	{
		var complete = Store(Offer(Rice, 1.00m), Offer(Milk, 2.00m));
		var partial = Store(Offer(Rice, 0.10m), Offer(Milk, 0.10m, ageInDays: 5));

		var comparison = BasketComparer.Compare(Lines, [partial, complete], SalesChannel.Shelf, Now);

		Assert.Equal([complete.StoreId], comparison.Ranking);
		var quote = comparison.Quotes.Single(candidate => candidate.StoreId == partial.StoreId);
		Assert.Equal((0.20m, 1), (quote.SubtotalEur, quote.EstimatedLines.Count));
		Assert.Equal(4.00m, comparison.Quotes.Single(candidate => candidate.StoreId == complete.StoreId).SubtotalEur);
		Assert.Null(comparison.Split);
	}

	/// <summary>
	/// Another channel or a price of a week old is missing, never filled from another store.
	/// </summary>
	[Fact]
	public void Compare_UnusablePrice_LeavesTheLineMissing()
	{
		var store = Store(Offer(Rice, 1.00m, ageInDays: 7), Offer(Milk, 1.00m) with { Channel = SalesChannel.Delivery });

		var comparison = BasketComparer.Compare(Lines, [store, Store(Offer(Rice, 1m), Offer(Milk, 1m))], SalesChannel.Shelf, Now);

		Assert.Equal(2, comparison.Quotes[0].MissingLineIds.Count);
	}

	/// <summary>
	/// A split is offered only between stores that hold everything.
	/// </summary>
	[Fact]
	public void Compare_TwoCompleteStores_OffersTheSaving()
	{
		var first = Store(Offer(Rice, 1.00m), Offer(Milk, 3.00m));
		var second = Store(Offer(Rice, 2.00m), Offer(Milk, 1.00m));

		var comparison = BasketComparer.Compare(Lines, [first, second], SalesChannel.Shelf, Now);

		Assert.NotNull(comparison.Split);
		Assert.Equal((3.00m, 2.00m), (comparison.Split.TotalEur, comparison.Split.SavingEur));
	}

	/// <summary>
	/// A reduced price applies only when its conditions are met.
	/// </summary>
	/// <param name="ended">The promotion is over.</param>
	/// <param name="minimum">The packs needed.</param>
	/// <param name="card">A card is needed.</param>
	/// <param name="expected">The cost.</param>
	[Theory]
	[InlineData(false, 1, false, 1.00)]
	[InlineData(true, 1, false, 2.00)]
	[InlineData(false, 3, false, 2.00)]
	[InlineData(false, 1, true, 2.00)]
	public void Compare_Promotion_NeedsItsConditions(bool ended, int minimum, bool card, double expected)
	{
		var promotion = new Promotion(0.50m, Now.AddDays(ended ? -1 : 1), minimum, card);
		var store = Store(Offer(Rice, 1.00m) with { Promotion = promotion });

		var comparison = BasketComparer.Compare([Lines[0]], [store], SalesChannel.Shelf, Now);

		Assert.Equal((decimal)expected, comparison.Quotes[0].SubtotalEur);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds a store.
	/// </summary>
	/// <param name="offers">The offers.</param>
	/// <returns>The store.</returns>
	private static BasketStore Store(params BasketOffer[] offers) => new(Guid.CreateVersion7(), offers);

	/// <summary>
	/// Builds a shelf offer of 500 grams.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="price">The price.</param>
	/// <param name="ageInDays">The age of the price.</param>
	/// <returns>The offer.</returns>
	private static BasketOffer Offer(Guid ingredientId, decimal price, int ageInDays = 0) =>
		new(Guid.CreateVersion7(), ingredientId, 500, QuantityUnit.Gram, SalesChannel.Shelf, price, Now.AddDays(-ageInDays), null, null);
	#endregion
}
