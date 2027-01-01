namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks custom amounts, undo, the own target and the weekly history.
/// </summary>
public sealed class WaterTests : AppContext
{
	#region Tests
	/// <summary>
	/// A drink can be undone, an earlier week read and an own target saved.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Water_UndoHistoryAndTarget_AreSent()
	{
		UseFakes();
		var entry = new WaterEntryView(Guid.NewGuid(), DateTimeOffset.UnixEpoch, 250, WaterSource.Custom);
		Api.Answers[typeof(HydrationDayView)] = new HydrationDayView(
			new DateOnly(2026, 12, 29), new HydrationTarget(2000, false, "p1", true), 250, 1750, [entry], []);
		Api.Answers[typeof(HydrationSettingsView)] = new HydrationSettingsView(
			new HydrationDetails(null, [200, 400], new TimeOnly(7, 0), new TimeOnly(22, 0), false, 6, null, null), 3);
		var screen = Render<Water>();
		await screen.WaitForElementAsync("button.vy-save-water");

		await screen.InvokeAsync(() => screen.Find("input.vy-target").ChangeAsync("2200"));
		await screen.InvokeAsync(() => screen.Find("button.vy-save-water").ClickAsync(new MouseEventArgs()));
		await screen.WaitForAssertionAsync(() => Assert.Contains("PUT hydration/settings", Api.Calls, StringComparer.Ordinal));
		await screen.Find("button.vy-earlier").ClickAsync(new MouseEventArgs());
		await screen.WaitForAssertionAsync(() => Assert.Contains("GET hydration/weeks/2026-12-21", Api.Calls, StringComparer.Ordinal));
		await screen.FindAll("button").First(button => button.TextContent.Contains("Undo", StringComparison.Ordinal)).ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"DELETE hydration/entries/{entry.Id}", Api.Calls, StringComparer.Ordinal));
	}
	#endregion
}
