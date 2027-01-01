namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that ready choices fill in whole forms, so that typing is the exception.
/// </summary>
public sealed class PresetTests : AppContext
{
	#region Tests
	/// <summary>
	/// A common task fills in its name, duration and moment.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task RoutinePreset_Tapped_FillsInForm()
	{
		UseFakes();
		IReadOnlyList<RoutineTaskView> none = [];
		Api.Answers[typeof(IReadOnlyList<RoutineTaskView>)] = none;
		var screen = Render<Routines>();
		await screen.WaitForElementAsync(".vy-routine-presets .vy-preset");
		Assert.Empty(screen.FindAll(".vy-routine-presets [aria-pressed]"));
		await screen.InvokeAsync(() => screen.Find(".vy-routine-presets .vy-preset").ClickAsync(new MouseEventArgs()));
		await screen.WaitForAssertionAsync(() => Assert.Equal("Shower", screen.Find("input.vy-task-name").GetAttribute("value")));
		Assert.Equal("10", screen.Find("input.vy-task-minutes").GetAttribute("value"));
	}

	/// <summary>
	/// A common product fills in the whole line of the pantry and of the shopping list.
	/// </summary>
	[Fact]
	public void GroceryPreset_Chosen_FillsInLine()
	{
		UseFakes();
		var pantry = Services.GetRequiredService<PantryViewModel>();
		var shopping = Services.GetRequiredService<ShoppingViewModel>();
		pantry.Fill(CommonGrocery.FrozenVegetables);
		shopping.Fill(CommonGrocery.Milk);
		Assert.Equal(("Frozen vegetables", 1, QuantityUnit.Kilogram, StorageKind.Frozen), (pantry.NewName, pantry.NewQuantity, pantry.NewUnit, pantry.NewStorage));
		Assert.Equal(("Milk", 1, QuantityUnit.Litre, Aisle.Dairy), (shopping.NewName, shopping.NewQuantity, shopping.NewUnit, shopping.NewAisle));
	}

	/// <summary>
	/// Every common task gives the form a name and a duration.
	/// </summary>
	[Fact]
	public void Fill_EveryRoutine_HasDuration() => Assert.All(Enum.GetValues<CommonRoutine>(), routine =>
	{
		var form = new RoutineTaskForm();
		form.Fill(routine, "Name");
		Assert.InRange(form.Minutes ?? 0, 1, 60);
		Assert.Equal("Name", form.Name);
	});

	/// <summary>
	/// Every common product has an amount, and only the last one has no shelf of its own.
	/// </summary>
	[Fact]
	public void Of_EveryGrocery_HasAisle()
	{
		Assert.All(Enum.GetValues<CommonGrocery>(), grocery => Assert.True(GroceryPreset.Of(grocery).Quantity > 0));
		Assert.Equal([CommonGrocery.ToiletPaper], Enum.GetValues<CommonGrocery>().Where(grocery => GroceryPreset.Of(grocery).Aisle == Aisle.Other));
	}
	#endregion
}
