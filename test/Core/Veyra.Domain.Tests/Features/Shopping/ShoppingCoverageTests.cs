namespace Veyra.Domain.Tests.Features.Shopping;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies how purchases, the pantry, removals and substitutes cover the needs of the coming days.
/// </summary>
public sealed class ShoppingCoverageTests
{
	#region Static Instances
	/// <summary>
	/// The ingredient the meals ask for.
	/// </summary>
	private static readonly Guid Milk = Guid.CreateVersion7();

	/// <summary>
	/// The ingredient offered as a substitute.
	/// </summary>
	private static readonly Guid OatDrink = Guid.CreateVersion7();

	/// <summary>
	/// The first day of the window.
	/// </summary>
	private static readonly DateOnly Monday = new(2026, 12, 14);
	#endregion

	#region Purchase Tests
	/// <summary>
	/// What was bought and eaten does not cover a later meal.
	/// </summary>
	[Fact]
	public void Regenerate_PurchaseEaten_AsksTheNewNeed()
	{
		var list = Create(500);
		Buy(list, list.Lines.Single());

		Recompute(list, 1, [], (0, 500), (4, 500));

		Assert.Equal(500m, Open(list).Single().ToBuy);
	}

	/// <summary>
	/// Buying less on purpose hides only the need that was shown, never later growth.
	/// </summary>
	[Fact]
	public void Regenerate_BoughtLessThanNeeded_AsksAllTheGrowth()
	{
		var list = Create(500);
		var line = list.Lines.Single();
		list.EditLine(line.StableId, 200m, null);
		Buy(list, line);

		Recompute(list, 0, [], (4, 1500));

		Assert.Equal(1000m, Open(list).Single().ToBuy);
	}

	/// <summary>
	/// Stock that a past meal used is not counted as eaten from the purchase.
	/// </summary>
	[Fact]
	public void Regenerate_PastMealUsedStock_KeepsThePurchase()
	{
		var list = Create(1000, 500);
		Buy(list, list.Lines.Single());

		Recompute(list, 1, [Stored(500, -1)], (0, 500), (4, 500));

		Assert.Empty(Open(list));
	}

	/// <summary>
	/// A pantry amount entered on the day of a purchase is taken to be that purchase, which asks too much rather than too
	/// little when it was other food.
	/// </summary>
	[Fact]
	public void Regenerate_PantryEnteredOnThePurchaseDay_CountsAsThePurchase()
	{
		var list = Create(500);
		Buy(list, list.Lines.Single());

		Recompute(list, 0, [Stored(500, 0)], (4, 1000));

		Assert.Equal(500m, Open(list).Single().ToBuy);
	}
	#endregion

	#region Day Order Tests
	/// <summary>
	/// An earlier meal takes the food first, whatever unit it is written in.
	/// </summary>
	[Fact]
	public void Cover_NeedsInTwoUnits_UsesFoodInDayOrder()
	{
		var stock = new PantryHolding(new StockLot(Milk, 100, QuantityUnit.Gram, null), []);
		var estimate = new StockEstimate([stock], [], new Dictionary<Guid, decimal?> { [Milk] = 100 });
		PlannedNeed[] needs = [new(Milk, QuantityUnit.Piece, Monday.AddDays(1), 1), new(Milk, QuantityUnit.Gram, Monday, 100)];

		var covered = estimate.Cover(needs, Monday);

		Assert.Equal((100m, 0m), (covered[(Milk, QuantityUnit.Gram)].FromStock, covered[(Milk, QuantityUnit.Piece)].FromStock));
	}
	#endregion

	#region Removal Tests
	/// <summary>
	/// A removal ends with the need it was about.
	/// </summary>
	[Fact]
	public void Regenerate_RemovedNeedDropped_AsksALaterNeed()
	{
		var list = Create(500);
		list.RemoveLine(list.Lines.Single().StableId);
		Recompute(list, 0, []);

		Recompute(list, 0, [], (4, 400));

		Assert.Equal(400m, Open(list).Single().ToBuy);
	}

	/// <summary>
	/// A removal is not forgotten because a day passed: a smaller need stays removed, and only the difference returns.
	/// </summary>
	[Fact]
	public void Regenerate_RemovedDayPassed_AsksOnlyBeyondTheRemoval()
	{
		var list = Create(500);
		list.RemoveLine(list.Lines.Single().StableId);
		Recompute(list, 1, [], (0, 500), (4, 400));
		Assert.Empty(Open(list));

		Recompute(list, 1, [], (0, 500), (4, 600));

		Assert.Equal(200m, Open(list).Single().ToBuy);
	}

	/// <summary>
	/// A past meal that the purchase fed does not use up the removal of a later amount.
	/// </summary>
	[Fact]
	public void Regenerate_PastMealFedByPurchase_KeepsTheRemoval()
	{
		var list = Create(500);
		Buy(list, list.Lines.Single());
		Recompute(list, 0, [], (0, 500), (4, 200));
		list.RemoveLine(Open(list).Single().StableId);

		Recompute(list, 1, [], (0, 500), (4, 200));

		Assert.Empty(Open(list));
	}
	#endregion

	#region Split Line Tests
	/// <summary>
	/// Unchecking the purchase leaves the edited rest and asks the remainder, without asking more than the need.
	/// </summary>
	[Fact]
	public void Regenerate_UncheckedPurchaseBesideEditedRest_KeepsTheTotal()
	{
		var list = Create(500);
		var bought = list.Lines.Single();
		Buy(list, bought);
		Recompute(list, 0, [], (4, 700));
		list.EditLine(Open(list).Single().StableId, 200m, null);
		list.Uncheck(bought.StableId);

		Recompute(list, 0, [], (4, 700));

		Assert.Equal(700m, list.Lines.Sum(line => line.ToBuy));
	}

	/// <summary>
	/// Of two open lines without an edited amount, the one with the chosen substitute stays.
	/// </summary>
	[Fact]
	public void Regenerate_UncheckedBesideSubstitute_KeepsTheSubstitute()
	{
		var list = Create(500);
		var bought = list.Lines.Single();
		Buy(list, bought);
		Recompute(list, 0, [], (4, 700));
		Replace(list, Open(list).Single());
		list.Uncheck(bought.StableId);

		Recompute(list, 0, [], (4, 700));

		var line = Assert.Single(list.Lines);
		Assert.Equal((OatDrink, 700m), (line.IngredientId.GetValueOrDefault(), line.ToBuy));
	}

	/// <summary>
	/// A line that asks for nothing beside a purchase is removed.
	/// </summary>
	[Fact]
	public void Regenerate_UncheckedAndNeedShrunk_LeavesNoEmptyLine()
	{
		var list = Create(500);
		var first = list.Lines.Single();
		Buy(list, first);
		Recompute(list, 0, [], (4, 700));
		var second = Open(list).Single();
		Buy(list, second);
		list.Uncheck(first.StableId);

		Recompute(list, 0, [], (4, 200));

		Assert.Equal(second.StableId, Assert.Single(list.Lines).StableId);
	}

	/// <summary>
	/// A bought substitute that became refused stays as it was and covers nothing.
	/// </summary>
	[Fact]
	public void Regenerate_BoughtSubstituteRefused_StaysAndAsksTheIngredientAgain()
	{
		var list = Create(500);
		var line = list.Lines.Single();
		Replace(list, line);
		Buy(list, line);
		var refused = new HashSet<Guid> { OatDrink };
		Assert.Empty(list.Purchases(refused, TimeZoneInfo.Utc));

		list.Regenerate([Draft(500, 0)], "mark", refused);

		Assert.True(line.IsChecked);
		Assert.Equal((OatDrink, 500m, 2m), (line.IngredientId.GetValueOrDefault(), line.ToBuy, line.ActualPriceEur.GetValueOrDefault()));
		var asked = Assert.Single(Open(list));
		Assert.Equal((Milk, 500m), (asked.IngredientId.GetValueOrDefault(), asked.ToBuy));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the middle of a day.
	/// </summary>
	/// <param name="day">The day, Monday being 0.</param>
	/// <returns>The instant.</returns>
	private static DateTimeOffset At(int day) => new(Monday.AddDays(day).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

	/// <summary>
	/// Puts a line in the basket on Monday.
	/// </summary>
	/// <param name="list">The list.</param>
	/// <param name="line">The line.</param>
	private static void Buy(ShoppingList list, ShoppingLine line) => Assert.True(list.BuyAsShown(line.StableId, 2m, At(0)).IsSuccess);

	/// <summary>
	/// Creates a week of one need of milk.
	/// </summary>
	/// <param name="needed">The amount needed.</param>
	/// <param name="fromStock">The amount the pantry covers.</param>
	/// <returns>The list.</returns>
	private static ShoppingList Create(decimal needed, decimal fromStock = 0) =>
		ShoppingList.Create(AccountId.New(), Monday, Monday.AddDays(6), "mark", [Draft(needed, fromStock)], DateTimeOffset.UnixEpoch).Value;

	/// <summary>
	/// A need of milk that offers the oat drink.
	/// </summary>
	/// <param name="needed">The amount needed.</param>
	/// <param name="fromStock">The amount the pantry covers.</param>
	/// <returns>The draft.</returns>
	private static LineDraft Draft(decimal needed, decimal fromStock) =>
		new(Milk, "Milk", needed, fromStock, QuantityUnit.Millilitre, null, null, null, Aisle.Dairy, [OatDrink]);

	/// <summary>
	/// Gives a pantry entry of milk.
	/// </summary>
	/// <param name="quantity">The amount.</param>
	/// <param name="day">The day it was stored, Monday being 0.</param>
	/// <returns>What the estimate reads of it.</returns>
	private static PantryHolding Stored(decimal quantity, int day)
	{
		var details = new PantryItemDetails(Milk, null, quantity, QuantityUnit.Millilitre, null, StorageKind.Ambient);
		var item = PantryItem.Create(AccountId.New(), details, AdjustmentReason.Corrected, At(day)).Value;
		var holding = PantryHolding.From(item, TimeZoneInfo.Utc);
		Assert.NotNull(holding);
		return holding;
	}

	/// <summary>
	/// Gives the lines still to buy.
	/// </summary>
	/// <param name="list">The list.</param>
	/// <returns>The unchecked lines.</returns>
	private static List<ShoppingLine> Open(ShoppingList list) => [.. list.Lines.Where(line => !line.IsChecked)];

	/// <summary>
	/// Computes the list again from the meals of the week, the pantry and what is in the basket.
	/// </summary>
	/// <param name="list">The list.</param>
	/// <param name="today">The day, Monday being 0.</param>
	/// <param name="pantry">The pantry.</param>
	/// <param name="meals">The meals of the week, past ones included.</param>
	private static void Recompute(ShoppingList list, int today, IReadOnlyList<PantryHolding> pantry, params (int Day, decimal Quantity)[] meals)
	{
		var refused = new HashSet<Guid>();
		var estimate = new StockEstimate(pantry, list.Purchases(refused, TimeZoneInfo.Utc), new Dictionary<Guid, decimal?>());
		var needs = meals.Select(meal => new PlannedNeed(Milk, QuantityUnit.Millilitre, Monday.AddDays(meal.Day), meal.Quantity)).ToList();
		var covered = estimate.Cover(needs, Monday.AddDays(today)).GetValueOrDefault((Milk, QuantityUnit.Millilitre)) ?? new NeedEstimate(0, 0, 0);
		List<LineDraft> drafts = meals.Any(meal => meal.Day >= today)
			? [Draft(covered.Needed, covered.FromStock) with { FromPurchases = covered.FromPurchases }]
			: [];
		Assert.True(list.Regenerate(drafts, "mark", refused).IsSuccess);
	}

	/// <summary>
	/// Takes the oat drink for a line.
	/// </summary>
	/// <param name="list">The list.</param>
	/// <param name="line">The line.</param>
	private static void Replace(ShoppingList list, ShoppingLine line)
	{
		var details = new IngredientDetails(new LocalizedText("Oat drink", null, null), new Nutrients(0, 0, 0, 0, 0, 0, 0, 0), [], [], [], [], MeasureUnit.Millilitre, null, null, Aisle.Dairy, false, null);
		var rules = new DietaryRules([], [], [], [], GuidanceExclusions.None);
		Assert.True(list.ReplaceLine(line.StableId, new LineReplacement(OatDrink, details, "Oat drink", null), rules).IsSuccess);
	}
	#endregion
}
