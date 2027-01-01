namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks own foods, own recipes, recent entries and copying yesterday.
/// </summary>
public sealed class FoodTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// The food day answered when nothing was eaten.
	/// </summary>
	private static readonly DaySummaryView EmptyDay = new(new DateOnly(2026, 12, 29), [], new Nutrients(0, 0, 0, 0, 0, 0, 0, 0), null, null, null, null, ["LowIntake"], false);
	#endregion

	#region Tests
	/// <summary>
	/// A recent entry can be logged again, and yesterday can be copied.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task FoodLog_RecentAndYesterday_AreSent()
	{
		UseFakes();
		var entry = new FoodEntryView(
			Guid.NewGuid(), new DateOnly(2026, 12, 28), DateTimeOffset.UnixEpoch, MealKind.Lunch, FoodSource.Food, Guid.NewGuid(), "Bread", 80, MeasureUnit.Gram, EmptyDay.Total, 1);
		Api.Answers[typeof(DaySummaryView)] = EmptyDay;
		Api.Answers[typeof(IReadOnlyList<FoodEntryView>)] = new[] { entry };
		Api.Answers[typeof(FoodEntryView)] = entry;
		Api.Answers[typeof(CopiedDayView)] = new CopiedDayView([], 0);
		var screen = Render<FoodLog>();
		var repeat = await screen.WaitForElementAsync("button.vy-repeat");

		await repeat.ClickAsync(new MouseEventArgs());
		await screen.WaitForAssertionAsync(() => Assert.Contains("POST tracking/entries", Api.Calls, StringComparer.Ordinal));
		await screen.Find("button.vy-copy").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("POST tracking/days/2026-12-29/copies", Api.Calls, StringComparer.Ordinal));
		Assert.Contains("much less than your target", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// A new own food is sent with its name.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task OwnFoods_Save_SendsFood()
	{
		UseFakes();
		var screen = Render<OwnFoods>();
		var name = await screen.WaitForElementAsync("input.vy-food-name");

		await name.ChangeAsync("Granola");
		foreach (var field in new[] { "vy-serving", "vy-kcal", "vy-protein", "vy-carbohydrate", "vy-fat" })
		{
			await screen.InvokeAsync(() => screen.Find($"input.{field}").ChangeAsync("10"));
		}

		await screen.InvokeAsync(() => screen.Find("button.vy-save-food").ClickAsync(new MouseEventArgs()));

		await screen.WaitForAssertionAsync(() => Assert.Contains("POST me/custom-foods", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// A recipe takes an ingredient from the search before it is sent.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task OwnRecipes_AddIngredient_SendsRecipe()
	{
		UseFakes();
		var oats = new IngredientSummaryView(Guid.NewGuid(), "Oats", MeasureUnit.Gram, null, Aisle.Pantry, []);
		Api.Answers[typeof(PageResultOfIngredientSummaryView)] = new PageResultOfIngredientSummaryView([oats], 1, 50, 1);
		var screen = Render<OwnRecipes>();
		var name = await screen.WaitForElementAsync("input.vy-recipe-name");

		await name.ChangeAsync("Porridge");
		await screen.Find("input.vy-ingredient").ChangeAsync("oat");
		await screen.Find("button.vy-find").ClickAsync(new MouseEventArgs());
		var found = await screen.WaitForElementAsync("button.vy-found");
		await found.ClickAsync(new MouseEventArgs());
		foreach (var field in new[] { "vy-recipe-servings", "vy-ingredient-quantity", "vy-prep", "vy-active", "vy-cleaning" })
		{
			await screen.InvokeAsync(() => screen.Find($"input.{field}").ChangeAsync("10"));
		}

		await screen.InvokeAsync(() => screen.Find("button.vy-save-recipe").ClickAsync(new MouseEventArgs()));

		await screen.WaitForAssertionAsync(() => Assert.Contains("POST me/custom-recipes", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// Editing in another language keeps the texts of the other languages.
	/// </summary>
	[Fact]
	public void LocalizedNames_Write_KeepsOtherLanguages()
	{
		var saved = new LocalizedText("Soup", "Soupe", null);

		var written = LocalizedNames.Write(saved, "Soep", AppLanguage.Dutch);

		Assert.Equal(new LocalizedText("Soup", "Soupe", "Soep"), written);
		Assert.Equal("Soup", LocalizedNames.Read(new LocalizedText("Soup", null, null), AppLanguage.French));
	}
	#endregion
}
