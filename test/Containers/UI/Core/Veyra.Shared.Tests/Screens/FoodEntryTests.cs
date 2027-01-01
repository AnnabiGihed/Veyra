namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks changing the quantity of a logged food and refusing an empty quantity.
/// </summary>
public sealed class FoodEntryTests : AppContext
{
	#region Tests
	/// <summary>
	/// A new quantity is sent for the chosen entry.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Edit_NewQuantity_IsSent()
	{
		var entry = Arrange();
		var screen = Render<FoodLog>();
		var edit = await screen.WaitForElementAsync("button.vy-edit-entry");

		await edit.ClickAsync(new MouseEventArgs());
		await screen.InvokeAsync(() => screen.Find("input.vy-edited-quantity").ChangeAsync("150"));
		await screen.Find("button.vy-save-entry").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"PUT tracking/entries/{entry.Id}", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// A quantity of zero is refused without a call.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Edit_Zero_IsRefused()
	{
		Arrange();
		var screen = Render<FoodLog>();
		var edit = await screen.WaitForElementAsync("button.vy-edit-entry");

		await edit.ClickAsync(new MouseEventArgs());
		await screen.InvokeAsync(() => screen.Find("input.vy-edited-quantity").ChangeAsync("0"));
		await screen.Find("button.vy-save-entry").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("above zero", screen.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => call.StartsWith("PUT", StringComparison.Ordinal));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Answers with a day that holds one entry, which is also among the recent ones, as it is for food logged today.
	/// </summary>
	/// <returns>The entry the fake day holds.</returns>
	private FoodEntryView Arrange()
	{
		UseFakes();
		var date = new DateOnly(2026, 12, 29);
		var nutrients = new Nutrients(200, 10, 0, 0, 0, 0, 0, 0);
		var entry = new FoodEntryView(Guid.NewGuid(), date, DateTimeOffset.UnixEpoch, MealKind.Lunch, FoodSource.Food, Guid.NewGuid(), "Oats", 100, MeasureUnit.Gram, nutrients, 2);
		Api.Answers[typeof(DaySummaryView)] = new DaySummaryView(date, [entry], nutrients, null, null, null, null, [], false);
		Api.Answers[typeof(IReadOnlyList<FoodEntryView>)] = new[] { entry };
		return entry;
	}
	#endregion
}
