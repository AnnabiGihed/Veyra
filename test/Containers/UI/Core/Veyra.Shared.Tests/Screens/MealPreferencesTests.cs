namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks saving the meal preferences and that nothing about allergies fails quietly.
/// </summary>
public sealed class MealPreferencesTests : AppContext
{
	#region Happy Path Tests
	/// <summary>
	/// Saving sends the preferences and confirms it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Save_Accepted_SendsAndConfirms()
	{
		Arrange(Allergen.Peanuts);
		var screen = Render<MealPreferences>();
		var save = await screen.WaitForElementAsync("button.vy-save-meal-preferences");

		await save.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("PUT meals/preferences", Api.Calls, StringComparer.Ordinal));
		Assert.Empty(screen.FindAll(".vy-not-saved"));
	}
	#endregion

	#region Safety Tests
	/// <summary>
	/// A save that fails stays visible and names the allergies that still apply.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Save_Fails_ShowsWhichAllergiesStillApply()
	{
		Arrange(Allergen.Peanuts);
		var screen = Render<MealPreferences>();
		var save = await screen.WaitForElementAsync("button.vy-save-meal-preferences");
		Api.Failure = ApiError.Unreachable();

		await save.ClickAsync(new MouseEventArgs());

		var alert = await screen.WaitForElementAsync(".vy-not-saved[role=alert]");
		Assert.Contains("Peanuts", alert.TextContent, StringComparison.Ordinal);
	}

	/// <summary>
	/// An allergy this version does not know raises an alert, locks the list and blocks saving.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Load_UnknownAllergy_AlertsAndBlocksSaving()
	{
		Arrange((Allergen)(-1));
		var screen = Render<MealPreferences>();

		var alert = await screen.WaitForElementAsync(".vy-allergy-alert[role=alert]");

		Assert.Contains("check every meal yourself", alert.TextContent, StringComparison.Ordinal);
		Assert.True(screen.Find("button.vy-save-meal-preferences").HasAttribute("disabled"));
	}

	/// <summary>
	/// Preferences that cannot be read show no form, so that no empty allergy list is mistaken for the saved one.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Load_Fails_ShowsNoForm()
	{
		UseFakes();
		Api.Failure = ApiError.Unreachable();

		var screen = Render<MealPreferences>();

		await screen.WaitForElementAsync("[role=alert]");
		Assert.Empty(screen.FindAll("button.vy-save-meal-preferences"));
		Assert.Empty(screen.FindAll(".vy-saved-allergies"));
	}

	/// <summary>
	/// A day chosen for one meal eaten out is saved for that meal, next to what was saved before.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task EatingOut_DayChosenForAMeal_IsSavedForThatMeal()
	{
		Arrange(Allergen.Milk);
		var screen = Render<MealPreferences>();
		await screen.WaitForElementAsync(".vy-eating-out");
		var dinner = screen.FindAll(".vy-eating-out fieldset").Single(row => string.Equals(row.QuerySelector("legend")?.TextContent, "Dinner", StringComparison.Ordinal));
		Assert.Single(dinner.QuerySelectorAll("input[checked]"));
		var lunch = screen.FindAll(".vy-eating-out fieldset").Single(row => string.Equals(row.QuerySelector("legend")?.TextContent, "Lunch", StringComparison.Ordinal));

		await screen.InvokeAsync(() => lunch.QuerySelector("input[aria-label=Monday]")!.ChangeAsync(new() { Value = true })); // Every row has the seven days.
		await screen.Find("button.vy-save-meal-preferences").ClickAsync(new());

		var saved = Assert.Single(Api.Bodies.OfType<SaveMealPreferencesRequest>());
		Assert.Equal(
			[new EatingOutSlot(DayOfWeek.Friday, MealKind.Dinner), new EatingOutSlot(DayOfWeek.Monday, MealKind.Lunch)],
			saved.Details.EatingOut);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Answers with preferences that hold one allergy.
	/// </summary>
	/// <param name="allergy">The one saved allergy.</param>
	private void Arrange(Allergen allergy)
	{
		UseFakes();
		var details = new MealPreferenceDetails([], [allergy], [], [], 80, 45, 90, [], 2, [MealKind.Dinner], [new EatingOutSlot(DayOfWeek.Friday, MealKind.Dinner)], 2, false, DayOfWeek.Sunday);
		Api.Answers[typeof(MealPreferencesView)] = new MealPreferencesView(details, [], 4);
	}
	#endregion
}
