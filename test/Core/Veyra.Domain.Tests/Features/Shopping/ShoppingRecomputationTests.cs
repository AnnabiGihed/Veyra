namespace Veyra.Domain.Tests.Features.Shopping;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies what a recomputation does with bought and removed lines, long names and pack counts.
/// </summary>
public sealed class ShoppingRecomputationTests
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
	/// The first day the test lists cover.
	/// </summary>
	private static readonly DateOnly Day = new(2026, 12, 14);
	#endregion

	#region Bought Line Tests
	/// <summary>
	/// A bought line keeps its amount and price; the growth of the need becomes a line of its own.
	/// </summary>
	[Fact]
	public void Regenerate_BoughtLineNeedGrows_KeepsThePurchaseAndAsksTheRest()
	{
		var list = Create(Draft(500));
		var bought = list.Lines.Single();
		list.BuyAsShown(bought.StableId, 2m, DateTimeOffset.UnixEpoch);

		Regenerate(list, Draft(700));
		Regenerate(list, Draft(700));

		Assert.Equal((true, 2m, 500m), (bought.IsChecked, bought.ActualPriceEur, bought.ToBuy));
		var rest = Assert.Single(list.Lines, line => !line.IsChecked);
		Assert.Equal((200m, 200m, 0m), (rest.ToBuy, rest.Needed, rest.FromStock));
		Assert.Equal(2, list.Lines.Count);
	}

	/// <summary>
	/// The rest goes when the need falls back to what was bought.
	/// </summary>
	[Fact]
	public void Regenerate_NeedFallsBackToTheBoughtAmount_DropsTheRest()
	{
		var list = Create(Draft(500));
		list.BuyAsShown(list.Lines.Single().StableId, null, DateTimeOffset.UnixEpoch);

		Regenerate(list, Draft(700));
		Regenerate(list, Draft(500));

		Assert.True(Assert.Single(list.Lines).IsChecked);
	}

	/// <summary>
	/// The rest of a bought substitute is asked as the same substitute.
	/// </summary>
	[Fact]
	public void Regenerate_BoughtSubstituteNeedGrows_AsksTheRestOfTheSubstitute()
	{
		var list = Create(Draft(500));
		var line = list.Lines.Single();
		var details = new IngredientDetails(new LocalizedText("Oat drink", null, null), new Nutrients(0, 0, 0, 0, 0, 0, 0, 0), [], [], [], [], MeasureUnit.Millilitre, null, null, Aisle.Dairy, false, null);
		Assert.True(list.ReplaceLine(line.StableId, new LineReplacement(OatDrink, details, "Oat drink", null), new([], [], [], [], GuidanceExclusions.None)).IsSuccess);
		list.BuyAsShown(line.StableId, null, DateTimeOffset.UnixEpoch);

		Regenerate(list, Draft(700));

		var rest = Assert.Single(list.Lines, candidate => !candidate.IsChecked);
		Assert.Equal((OatDrink, Milk, "Oat drink", 200m), (rest.IngredientId!.Value, rest.ReplacedIngredientId!.Value, rest.Name, rest.ToBuy)); // A rest of a substitute has both.
	}
	#endregion

	#region Removed Line Tests
	/// <summary>
	/// A removed computed line stays away until the need grows, and then asks only the difference; a need that fell
	/// lowers what is remembered as removed.
	/// </summary>
	[Fact]
	public void Regenerate_RemovedLine_ReturnsOnlyWhenTheNeedGrows()
	{
		var list = Create(Draft(500));
		list.RemoveLine(list.Lines.Single().StableId);

		Regenerate(list, Draft(500));
		Regenerate(list, Draft(300));
		Assert.Empty(list.Lines);
		Regenerate(list, Draft(600));

		var returned = Assert.Single(list.Lines);
		Assert.Equal((false, 300m), (returned.IsChecked, returned.ToBuy));
		Regenerate(list, Draft(400));
		Assert.Single(list.Lines);
	}

	/// <summary>
	/// A removed rest stays away while the purchase stands.
	/// </summary>
	[Fact]
	public void Regenerate_RemovedRest_StaysRemoved()
	{
		var list = Create(Draft(500));
		list.BuyAsShown(list.Lines.Single().StableId, null, DateTimeOffset.UnixEpoch);
		Regenerate(list, Draft(700));
		list.RemoveLine(list.Lines.Single(line => !line.IsChecked).StableId);

		Regenerate(list, Draft(700));

		Assert.True(Assert.Single(list.Lines).IsChecked);
	}
	#endregion

	#region Edited Line Tests
	/// <summary>
	/// A line with an amount of the person's own keeps its packs however often nothing changes.
	/// </summary>
	[Fact]
	public void Regenerate_EditedLineNothingToBuy_KeepsItsPacks()
	{
		var draft = Draft(500) with { ProductId = OatDrink, PackQuantity = 300, Packs = 2 };
		var list = Create(draft);
		var first = list.Lines.Single();
		list.BuyAsShown(first.StableId, null, DateTimeOffset.UnixEpoch);
		Regenerate(list, draft with { Needed = 900 });
		var second = list.Lines.Single(line => !line.IsChecked);
		list.EditLine(second.StableId, 400m, null);
		list.Uncheck(first.StableId);
		var covered = Draft(400) with { FromStock = 400 };

		Regenerate(list, covered);
		var once = second.Packs;
		Regenerate(list, covered);

		Assert.Equal((2, 2), (once, second.Packs));
	}
	#endregion

	#region Added Line Tests
	/// <summary>
	/// A line of an ingredient takes the whole name of the catalogue; a typed name keeps its own limit.
	/// </summary>
	[Fact]
	public void AddLine_LongName_IsLimitedOnlyForTypedNames()
	{
		var list = Create(Draft(500));
		var name = new string('a', ShoppingList.MaximumNameLength + 1);

		var ofIngredient = list.AddLine(Draft(1) with { IngredientId = OatDrink, Name = name });
		var typed = list.AddLine(Draft(1) with { IngredientId = null, Name = name });

		Assert.True(ofIngredient.IsSuccess);
		Assert.Equal("Shopping.Line.Invalid", typed.Error.Code);
	}

	/// <summary>
	/// An amount that rounds to nothing is refused.
	/// </summary>
	[Fact]
	public void AddLine_AmountRoundingToZero_Fails()
	{
		var list = Create(Draft(500));

		var result = list.AddLine(Draft(0.0004m));

		Assert.Equal("Shopping.Line.Invalid", result.Error.Code);
	}
	#endregion

	#region Pack Tests
	/// <summary>
	/// A pack that holds a fraction of pieces is not counted one time too often.
	/// </summary>
	/// <param name="gramsPerPiece">The weight of a piece; the pack weighs 500 grams.</param>
	/// <param name="pieces">The pieces to buy.</param>
	/// <param name="packs">The packs expected.</param>
	[Theory]
	[InlineData(6, 250, 3)]
	[InlineData(3, 500, 3)]
	[InlineData(6, 251, 4)]
	public void Choose_PackOfConvertedPieces_CountsWholePacks(int gramsPerPiece, int pieces, int packs)
	{
		var pack = new PackOption(Guid.CreateVersion7(), null, 500m / gramsPerPiece);
		var list = Create(Draft(pieces) with { Unit = QuantityUnit.Piece });

		list.EditLine(list.Lines.Single().StableId, null, pack);

		Assert.Equal(packs, list.Lines.Single().Packs);
		Assert.Equal(packs, PackChooser.Choose([pack], pieces, new HashSet<Guid>())?.Packs);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a list of one line.
	/// </summary>
	/// <param name="draft">The line.</param>
	/// <returns>The list.</returns>
	private static ShoppingList Create(LineDraft draft) =>
		ShoppingList.Create(AccountId.New(), Day, Day.AddDays(6), "mark", [draft], DateTimeOffset.UnixEpoch).Value;

	/// <summary>
	/// A need of milk that offers the oat drink.
	/// </summary>
	/// <param name="needed">The amount.</param>
	/// <returns>The draft.</returns>
	private static LineDraft Draft(decimal needed) =>
		new(Milk, "Milk", needed, 0, QuantityUnit.Millilitre, null, null, null, Aisle.Dairy, [OatDrink]);

	/// <summary>
	/// Computes the list again with one need, less what is in the basket.
	/// </summary>
	/// <param name="list">The list.</param>
	/// <param name="draft">The need.</param>
	private static void Regenerate(ShoppingList list, LineDraft draft)
	{
		var refused = new HashSet<Guid>();
		var estimate = new StockEstimate([], list.Purchases(refused, TimeZoneInfo.Utc), new Dictionary<Guid, decimal?>());
		var covered = estimate.Cover([new PlannedNeed(Milk, draft.Unit, Day, draft.Needed)], Day)[(Milk, draft.Unit)];
		Assert.True(list.Regenerate([draft with { FromPurchases = covered.FromPurchases }], "mark", refused).IsSuccess);
	}
	#endregion
}
