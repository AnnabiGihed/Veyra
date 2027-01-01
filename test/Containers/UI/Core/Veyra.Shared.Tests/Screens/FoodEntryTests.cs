namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks changing the quantity of a logged food and refusing an empty quantity.
/// </summary>
public sealed class FoodEntryTests : AppContext
{
	#region Constants
	/// <summary>
	/// A valid barcode the fake server has no food for.
	/// </summary>
	private const string UnknownBarcode = "5400141213232";
	#endregion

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

	/// <summary>
	/// A target behind which nobody checked the numbers says so in the food log too.
	/// </summary>
	/// <param name="isReviewed">Whether the numbers were approved.</param>
	/// <param name="expected">How many notes appear.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(false, 1)]
	[InlineData(true, 0)]
	public async Task FoodLog_Target_ShowsWhetherItWasReviewed(bool isReviewed, int expected)
	{
		Arrange();
		var day = (DaySummaryView)Api.Answers[typeof(DaySummaryView)];
		Api.Answers[typeof(DaySummaryView)] = day with { TargetKcal = 2000, IsTargetReviewed = isReviewed };

		var screen = Render<FoodLog>();

		await screen.WaitForAssertionAsync(() => Assert.Contains("2000", screen.Markup, StringComparison.Ordinal));
		Assert.Equal(expected, screen.FindAll("p.vy-unreviewed").Count);
	}

	/// <summary>
	/// A barcode that no food has leads to adding it as an own food.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Search_UnknownBarcode_OffersToAddIt()
	{
		Arrange();
		var screen = Render<FoodLog>();
		var term = await screen.WaitForElementAsync("input[type=search]");

		await term.ChangeAsync(UnknownBarcode);
		await screen.Find("button.vy-search").ClickAsync(new MouseEventArgs());

		var link = await screen.WaitForElementAsync("a.vy-add-barcode");
		Assert.Equal($"food/mine?barcode={UnknownBarcode}", link.GetAttribute("href"));
	}

	/// <summary>
	/// The own foods screen looks up the barcode it was opened with.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task OwnFoods_OpenedWithBarcode_LooksItUp()
	{
		UseFakes();
		Services.GetRequiredService<NavigationManager>().NavigateTo($"food/mine?barcode={UnknownBarcode}");

		var screen = Render<OwnFoods>();

		await screen.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => call.Contains(UnknownBarcode, StringComparison.Ordinal)));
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
