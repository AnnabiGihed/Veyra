namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the bar at the bottom: what it marks as current and how More opens and closes.
/// </summary>
public sealed class NavigationTests : AppContext
{
	#region Tests
	/// <summary>
	/// The bar has four destinations and More, and marks the open section.
	/// </summary>
	[Fact]
	public void Bar_OpenSection_IsMarkedAsCurrent()
	{
		UseFakes();
		Services.GetRequiredService<NavigationManager>().NavigateTo("shopping/preferences");

		var layout = Render<MainLayout>();

		Assert.Equal(4, layout.FindAll("div.vy-bar a.vy-bar-item").Count);
		var current = Assert.Single(layout.FindAll("[aria-current]"));
		Assert.EndsWith("shopping", current.GetAttribute("href"), StringComparison.Ordinal);
	}

	/// <summary>
	/// More shows the other sections and closes again when one of them is opened.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task More_Opened_ClosesAfterNavigation()
	{
		UseFakes();
		var layout = Render<MainLayout>();
		Assert.Empty(layout.FindAll("ul.vy-more-panel"));

		await layout.InvokeAsync(() => layout.Find("button.vy-more-toggle").ClickAsync(new MouseEventArgs()));
		Assert.NotEmpty(layout.FindAll("ul.vy-more-panel a"));
		Assert.Equal("true", layout.Find("button.vy-more-toggle").GetAttribute("aria-expanded"));

		await layout.InvokeAsync(() => Services.GetRequiredService<NavigationManager>().NavigateTo("water"));

		await layout.WaitForAssertionAsync(() => Assert.Empty(layout.FindAll("ul.vy-more-panel")));
		Assert.Equal("true", layout.Find("button.vy-more-toggle").GetAttribute("aria-current"));
	}

	/// <summary>
	/// More closes when the person taps beside it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task More_TapBeside_Closes()
	{
		UseFakes();
		var layout = Render<MainLayout>();
		await layout.InvokeAsync(() => layout.Find("button.vy-more-toggle").ClickAsync(new MouseEventArgs()));

		await layout.InvokeAsync(() => layout.Find("div.vy-more-scrim").ClickAsync(new MouseEventArgs()));

		Assert.Empty(layout.FindAll("ul.vy-more-panel"));
		Assert.Empty(layout.FindAll("div.vy-more-scrim"));
	}
	#endregion
}
