namespace Veyra.Domain.Tests.Features.Shopping;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies editing and replacing lines of a shopping list, and how both survive a recomputation.
/// </summary>
public sealed class ShoppingLineChangeTests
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
	/// The single day the test lists cover.
	/// </summary>
	private static readonly DateOnly Day = new(2026, 12, 14);
	#endregion

	#region Edit Tests
	/// <summary>
	/// A new amount keeps the demand and rounds the packs up again.
	/// </summary>
	[Fact]
	public void EditLine_NewQuantity_KeepsTheDemandAndRecountsPacks()
	{
		var list = Create();
		var line = list.Lines.Single();

		var result = list.EditLine(line.StableId, 1200m, null);

		Assert.True(result.IsSuccess);
		Assert.Equal((500m, 1200m, 3), (line.Needed, line.ToBuy, line.Packs));
		Assert.Equal((2, 2), (list.Version, list.Revision));
	}

	/// <summary>
	/// A new product changes the pack.
	/// </summary>
	[Fact]
	public void EditLine_NewProduct_TakesItsPack()
	{
		var list = Create();
		var line = list.Lines.Single();
		var product = Guid.CreateVersion7();

		list.EditLine(line.StableId, null, new PackOption(product, null, 200m));

		Assert.Equal((product, 3), (line.ProductId, line.Packs));
	}

	/// <summary>
	/// Nothing to change and amounts outside the limits are refused.
	/// </summary>
	/// <param name="quantity">The amount.</param>
	[Theory]
	[InlineData(null)]
	[InlineData(0.0)]
	[InlineData(0.0004)]
	[InlineData(100001.0)]
	public void EditLine_InvalidInput_Fails(double? quantity)
	{
		var list = Create();

		var result = list.EditLine(list.Lines.Single().StableId, (decimal?)quantity, null);

		Assert.Equal("Shopping.Line.Invalid", result.Error.Code);
	}

	/// <summary>
	/// A checked line cannot be edited or replaced.
	/// </summary>
	[Fact]
	public void EditAndReplace_CheckedLine_Fail()
	{
		var list = Create();
		var line = list.Lines.Single();
		list.BuyAsShown(line.StableId, null, DateTimeOffset.UnixEpoch);

		Assert.Equal("Shopping.Line.Checked", list.EditLine(line.StableId, 5m, null).Error.Code);
		Assert.Equal("Shopping.Line.Checked", list.ReplaceLine(line.StableId, Replacement(OatDrink), Rules()).Error.Code);
	}
	#endregion

	#region Replacement Tests
	/// <summary>
	/// The substitute takes the place and the origin stays known, so that it can be chosen again.
	/// </summary>
	[Fact]
	public void ReplaceLine_OfferedSubstitute_KeepsTheOrigin()
	{
		var list = Create();
		var line = list.Lines.Single();

		var result = list.ReplaceLine(line.StableId, Replacement(OatDrink), Rules());

		Assert.True(result.IsSuccess);
		Assert.Equal((OatDrink, Milk, 500m, false), (line.IngredientId, line.ReplacedIngredientId, line.ToBuy, line.IsManual));
		Assert.Equal([Milk], line.SubstituteIds);
		Assert.True(list.ReplaceLine(line.StableId, Replacement(Milk), Rules()).IsSuccess);
		Assert.Null(line.ReplacedIngredientId);
	}

	/// <summary>
	/// Only offered substitutes are accepted.
	/// </summary>
	[Fact]
	public void ReplaceLine_NotOffered_Fails()
	{
		var list = Create();

		var result = list.ReplaceLine(list.Lines.Single().StableId, Replacement(Guid.CreateVersion7()), Rules());

		Assert.Equal("Shopping.Line.SubstituteNotOffered", result.Error.Code);
	}

	/// <summary>
	/// A substitute with an allergen of the person is refused.
	/// </summary>
	[Fact]
	public void ReplaceLine_Allergen_Fails()
	{
		var list = Create();
		var line = list.Lines.Single();

		var result = list.ReplaceLine(line.StableId, Replacement(OatDrink), Rules(Allergen.Gluten));

		Assert.Equal("Shopping.Line.SubstituteNotAllowed", result.Error.Code);
		Assert.Equal(Milk, line.IngredientId);
	}

	/// <summary>
	/// A substitute professional guidance excludes is refused.
	/// </summary>
	[Fact]
	public void ReplaceLine_GuidanceExclusion_Fails()
	{
		var list = Create();
		var rules = Rules() with { Guidance = new GuidanceExclusions([], [], [OatDrink]) };

		var result = list.ReplaceLine(list.Lines.Single().StableId, Replacement(OatDrink), rules);

		Assert.Equal("Shopping.Line.SubstituteNotAllowed", result.Error.Code);
	}
	#endregion

	#region Regeneration Tests
	/// <summary>
	/// Computing the list again keeps the substitute and follows the new demand.
	/// </summary>
	[Fact]
	public void Regenerate_ReplacedLine_KeepsTheSubstitute()
	{
		var list = Create();
		var line = list.Lines.Single();
		list.ReplaceLine(line.StableId, Replacement(OatDrink), Rules());

		list.Regenerate([Draft(800m)], "m2", new HashSet<Guid>());

		Assert.Same(line, list.Lines.Single());
		Assert.Equal((OatDrink, Milk, 800m), (line.IngredientId, line.ReplacedIngredientId, line.ToBuy));
	}

	/// <summary>
	/// A substitute that is refused by now and not yet bought gives way to the ingredient of the meals.
	/// </summary>
	[Fact]
	public void Regenerate_RefusedSubstitute_RestoresTheOrigin()
	{
		var list = Create();
		var line = list.Lines.Single();
		list.ReplaceLine(line.StableId, Replacement(OatDrink), Rules());

		list.Regenerate([Draft(500m)], "m2", new HashSet<Guid> { OatDrink });

		Assert.Equal((Milk, false), (line.IngredientId, line.IsChecked));
		Assert.Null(line.ReplacedIngredientId);
	}

	/// <summary>
	/// A larger demand does not overwrite the amount or product the person chose; what their line does not stand for is
	/// asked on a line of its own.
	/// </summary>
	[Fact]
	public void Regenerate_EditedLine_KeepsTheChoices()
	{
		var list = Create();
		var line = list.Lines.Single();
		var product = Guid.CreateVersion7();
		list.EditLine(line.StableId, 600m, new PackOption(product, null, 200m));

		list.Regenerate([Draft(900m)], "m2", new HashSet<Guid>());

		Assert.Equal((600m, 600m, product, 3), (line.Needed, line.ToBuy, line.ProductId, line.Packs));
		Assert.Equal(LineEdits.Quantity | LineEdits.Product, line.Edits);
		Assert.Equal(300m, Assert.Single(list.Lines, other => other != line).ToBuy);
	}

	/// <summary>
	/// A changed line stays when no meal asks for it anymore.
	/// </summary>
	[Fact]
	public void Regenerate_EditedLineWithoutDemand_Stays()
	{
		var list = Create();
		var line = list.Lines.Single();
		list.EditLine(line.StableId, 600m, null);

		list.Regenerate([], "m2", new HashSet<Guid>());

		Assert.Same(line, list.Lines.Single());
		Assert.Equal((0m, 600m), (line.Needed, line.ToBuy));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Makes a list with one line that offers a substitute.
	/// </summary>
	/// <returns>The list.</returns>
	private static ShoppingList Create() => ShoppingList.Create(new AccountId(Guid.CreateVersion7()), Day, Day, "m1", [Draft(500m)], DateTimeOffset.UnixEpoch).Value;

	/// <summary>
	/// Describes the demand.
	/// </summary>
	/// <param name="needed">The amount.</param>
	/// <returns>The draft.</returns>
	private static LineDraft Draft(decimal needed) =>
		new(Milk, "Milk", needed, 0, QuantityUnit.Millilitre, Guid.CreateVersion7(), 500m, 1, Aisle.Other, [OatDrink]);

	/// <summary>
	/// Describes a substitute that holds gluten.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <returns>The replacement.</returns>
	private static LineReplacement Replacement(Guid ingredientId) =>
		new(
			ingredientId,
			new IngredientDetails(
				new LocalizedText("Drink", "Drink", "Drink"),
				new Nutrients(0, 0, 0, 0, 0, 0, 0, 0),
				ingredientId == OatDrink ? [Allergen.Gluten] : [],
				[],
				[],
				[],
				MeasureUnit.Millilitre,
				null,
				null,
				Aisle.Other,
				false,
				null),
			"Drink",
			null);

	/// <summary>
	/// Gives the rules of a person.
	/// </summary>
	/// <param name="allergies">The allergies.</param>
	/// <returns>The rules.</returns>
	private static DietaryRules Rules(params Allergen[] allergies) => new(allergies, [], [], [], GuidanceExclusions.None);
	#endregion
}
