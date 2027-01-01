namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks eating out, unavailable ingredients, leftovers and batch cooking.
/// </summary>
public sealed class MealTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// The ingredient the person cannot get.
	/// </summary>
	private static readonly IngredientNameView Leek = new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Leek");

	/// <summary>
	/// A meal eaten from leftovers with a substitution.
	/// </summary>
	private static readonly MealSlotView Slot = new(
		Guid.Parse("33333333-3333-3333-3333-333333333333"), new DateOnly(2026, 12, 29), MealKind.Dinner, SlotState.Planned, Guid.NewGuid(), 1, "Soup", 2, 2, false,
		Guid.NewGuid(), new DateOnly(2026, 12, 28), [], [new SubstitutionView(Leek, new IngredientNameView(Guid.NewGuid(), "Onion"))], [], null, null, false, null);

	/// <summary>
	/// The plan of the week.
	/// </summary>
	private static readonly MealPlanView Plan = new(
		Guid.NewGuid(), new DateOnly(2026, 12, 28), 1, 1, MealPlanStatus.Active, "p1", true, [Slot],
		[new BatchSession(new DateOnly(2026, 12, 28), [Guid.NewGuid()], 30, 20, 10)], null, null);
	#endregion

	#region Tests
	/// <summary>
	/// Leftovers, substitutions and batch cooking are explained, and eating out is sent for the slot.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Meals_EatingOut_IsSent()
	{
		UseFakes();
		Api.Answers[typeof(MealPlanView)] = Plan;
		var screen = Render<Meals>();
		var out_ = await screen.WaitForElementAsync("button.vy-out");

		await out_.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"PUT meals/plans/2026-12-28/slots/{Slot.StableId}/eating-out", Api.Calls, StringComparer.Ordinal));
		Assert.Contains("Leftovers from", screen.Markup, StringComparison.Ordinal);
		Assert.Contains("Leek replaced by Onion", screen.Markup, StringComparison.Ordinal);
		Assert.Contains("Cooking in one go", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// An ingredient that cannot be had is added to the list the server keeps.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Meals_Unavailable_SendsList()
	{
		UseFakes();
		Api.Answers[typeof(MealPlanView)] = Plan;
		Api.Answers[typeof(RecipeView)] = new RecipeView(
			Slot.RecipeId.GetValueOrDefault(), false, 1, "Soup", Cuisine.Belgian, 2, [MealKind.Dinner],
			[new RecipeLineView(Leek, 200, MeasureUnit.Gram, false, [])], [], [], 10, 10, 10, 5, [], [], new Nutrients(0, 0, 0, 0, 0, 0, 0, 0));
		var screen = Render<Meals>();
		await (await screen.WaitForElementAsync("button.vy-open")).ClickAsync(new MouseEventArgs());

		await (await screen.WaitForElementAsync("button.vy-unavailable")).ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("PUT meals/unavailable-ingredients", Api.Calls, StringComparer.Ordinal));
	}
	#endregion
}
