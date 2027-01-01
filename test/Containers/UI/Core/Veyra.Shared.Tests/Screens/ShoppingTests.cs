namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks shopping lines, prices, a skipped trip, preferences and the pantry.
/// </summary>
public sealed class ShoppingTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// One line with a product and a substitute.
	/// </summary>
	private static readonly ShoppingLineView Line = new(
		Guid.Parse("44444444-4444-4444-4444-444444444444"), false, Guid.NewGuid(), "Milk", 1, 0, 1, QuantityUnit.Litre, Guid.NewGuid(), "Semi-skimmed", 1, 1, Aisle.Dairy,
		[new IngredientNameView(Guid.NewGuid(), "Oat drink")], false, null);

	/// <summary>
	/// The open shopping list the fake API answers with.
	/// </summary>
	private static readonly ShoppingListView List = new(
		Guid.Parse("55555555-5555-5555-5555-555555555555"), new DateOnly(2026, 12, 29), new DateOnly(2027, 1, 4), 1, 1, ShoppingListStatus.Open, null, [Line]);
	#endregion

	#region Tests
	/// <summary>
	/// A line of one's own is added, a price is recorded and a line is removed.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Shopping_LinesAndPrice_AreSent()
	{
		UseFakes();
		Api.Answers[typeof(ShoppingListView)] = List;
		var screen = Render<Shopping>();
		var name = await screen.WaitForElementAsync("input.vy-line-name");

		await name.ChangeAsync("Candles");
		await screen.Find("button.vy-add-line").ClickAsync(new MouseEventArgs());
		await screen.WaitForAssertionAsync(() => Assert.Contains($"POST shopping/lists/{List.Id}/lines", Api.Calls, StringComparer.Ordinal));
		await screen.Find("input.vy-price").ChangeAsync("1.29");
		await screen.WaitForAssertionAsync(() => Assert.Contains($"POST shopping/lists/{List.Id}/lines/{Line.StableId}/check", Api.Calls, StringComparer.Ordinal));
		await screen.Find("button.vy-remove-line").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"DELETE shopping/lists/{List.Id}/lines/{Line.StableId}", Api.Calls, StringComparer.Ordinal));
		Assert.Contains("Oat drink", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// A skipped trip offers the fallback meal, which replaces the planned one.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Shopping_Skip_OffersFallbackMeal()
	{
		UseFakes();
		var date = new DateOnly(2026, 12, 30);
		var slot = new MealSlotView(
			Guid.NewGuid(), date, MealKind.Dinner, SlotState.Planned, Guid.NewGuid(), 1, "Fish", 1, 1, false, null, null, [], [], [], null, null, false, null);
		Api.Answers[typeof(ShoppingListView)] = List;
		Api.Answers[typeof(SkippedTripView)] = new SkippedTripView(List, [new FallbackMealView(date, MealKind.Dinner, slot.RecipeId, "Fish", Guid.NewGuid(), "Omelette")]);
		Api.Answers[typeof(MealPlanView)] = new MealPlanView(Guid.NewGuid(), new DateOnly(2026, 12, 28), 1, 1, MealPlanStatus.Active, "p1", true, [slot], [], null, null);
		var screen = Render<Shopping>();
		await (await screen.WaitForElementAsync("button.vy-skip")).ClickAsync(new MouseEventArgs());

		await (await screen.WaitForElementAsync("button.vy-fallback")).ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"POST meals/plans/2026-12-28/slots/{slot.StableId}/swap", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// Switching on the evening summary is part of the saved preferences.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ShoppingPreferences_EveningSummary_IsSaved()
	{
		UseFakes();
		var screen = Render<ShoppingPreferences>();
		var evening = await screen.WaitForElementAsync("input.vy-evening");

		await evening.ChangeAsync(true);
		await screen.InvokeAsync(() => screen.FindAll("input[type=time]")[0].ChangeAsync("10:00:00"));
		await screen.InvokeAsync(() => screen.Find("button.vy-save-preferences").ClickAsync(new MouseEventArgs()));

		await screen.WaitForAssertionAsync(() => Assert.Contains("PUT shopping/preferences", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// The pantry warns about expiry, reads further pages and corrects an item.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Pantry_PagesAndCorrects()
	{
		UseFakes();
		var item = new PantryItemView(Guid.NewGuid(), null, "Yoghurt", 2, QuantityUnit.Piece, new DateOnly(2026, 12, 28), StorageKind.Refrigerated, 1);
		Api.Answers[typeof(PageResultOfPantryItemView)] = new PageResultOfPantryItemView([item], 1, 100, 101);
		var screen = Render<Pantry>();
		await (await screen.WaitForElementAsync("button.vy-more")).ClickAsync(new MouseEventArgs());
		await screen.WaitForAssertionAsync(() => Assert.Contains("GET pantry/items?page=2&pageSize=100", Api.Calls, StringComparer.Ordinal));

		await screen.Find("button.vy-edit").ClickAsync(new MouseEventArgs());
		await screen.Find("button.vy-add").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"PUT pantry/items/{item.Id}", Api.Calls, StringComparer.Ordinal));
		Assert.Contains("Expired", screen.Markup, StringComparison.Ordinal);
	}
	#endregion
}
