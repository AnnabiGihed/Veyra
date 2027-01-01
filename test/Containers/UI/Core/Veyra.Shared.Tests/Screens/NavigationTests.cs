namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Components;
using Veyra.Shared.Tests.Fakes;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the bar and the side menu: what they mark as current and how the menu opens and closes.
/// </summary>
public sealed class NavigationTests : AppContext
{
	#region Fields
	/// <summary>
	/// The phone's Back button, which only an open menu may answer.
	/// </summary>
	private readonly FakeBackButton back = new();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="NavigationTests"/> class.
	/// </summary>
	public NavigationTests() => Services.AddSingleton<IBackButton>(back);
	#endregion

	#region Tests
	/// <summary>
	/// The bar has four destinations and marks the open section.
	/// </summary>
	[Fact]
	public void Bar_OpenSection_IsMarkedAsCurrent()
	{
		UseFakes();
		Services.GetRequiredService<NavigationManager>().NavigateTo("shopping/preferences");

		var layout = Render<MainLayout>();

		Assert.Equal(4, layout.FindAll("div.vy-bar a.vy-bar-item").Count);
		var current = Assert.Single(layout.FindAll("div.vy-bar [aria-current]"));
		Assert.EndsWith("shopping", current.GetAttribute("href"), StringComparison.Ordinal);
	}

	/// <summary>
	/// The menu lists every section, hides the page behind it and closes when a section is opened.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Menu_Opened_ListsEverySectionAndClosesAfterNavigation()
	{
		UseFakes();
		var layout = Render<MainLayout>();
		Assert.False(IsOpen(layout));

		await layout.InvokeAsync(() => layout.Find("button.vy-menu").ClickAsync(new MouseEventArgs()));
		Assert.True(IsOpen(layout));
		Assert.Equal(12, layout.FindAll("nav.vy-side a").Count);
		Assert.Equal("true", layout.Find("button.vy-menu").GetAttribute("aria-expanded"));
		Assert.True(layout.Find("div.vy-page").HasAttribute("inert"));

		await layout.InvokeAsync(() => Services.GetRequiredService<NavigationManager>().NavigateTo("water"));

		await layout.WaitForAssertionAsync(() => Assert.False(IsOpen(layout)));
		Assert.Null(back.Pressed);
		Assert.EndsWith("water", layout.Find("nav.vy-side [aria-current]").GetAttribute("href"), StringComparison.Ordinal);
	}

	/// <summary>
	/// The menu closes when the person taps beside it or on its close button.
	/// </summary>
	/// <param name="selector">What is tapped.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData("div.vy-scrim")]
	[InlineData("button.vy-side-close")]
	public async Task Menu_TapToClose_Closes(string selector)
	{
		UseFakes();
		var layout = Render<MainLayout>();
		await layout.InvokeAsync(() => layout.Find("button.vy-menu").ClickAsync(new MouseEventArgs()));

		await layout.InvokeAsync(() => layout.Find(selector).ClickAsync(new MouseEventArgs()));

		Assert.False(IsOpen(layout));
		Assert.Null(back.Pressed);
		Assert.False(layout.Find("div.vy-page").HasAttribute("inert"));
	}

	/// <summary>
	/// Escape closes the menu, as it does for any overlay.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Menu_Escape_Closes()
	{
		UseFakes();
		var layout = Render<MainLayout>();
		await layout.InvokeAsync(() => layout.Find("button.vy-menu").ClickAsync(new MouseEventArgs()));

		await layout.InvokeAsync(() => layout.Find("div.vy-shell").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" }));

		Assert.False(IsOpen(layout));
		Assert.Null(back.Pressed);
	}

	/// <summary>
	/// Back closes the menu once; with the menu closed it has its usual effect again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Menu_BackButton_ClosesAndReleasesBack()
	{
		UseFakes();
		var layout = Render<MainLayout>();
		await layout.InvokeAsync(() => layout.Find("button.vy-menu").ClickAsync(new MouseEventArgs()));
		Assert.NotNull(back.Pressed);

		await layout.InvokeAsync(back.Pressed);

		await layout.WaitForAssertionAsync(() => Assert.False(IsOpen(layout)));
		Assert.Null(back.Pressed);
	}

	/// <summary>
	/// A layout that goes away with its menu open, such as at sign-out, does not keep Back.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Menu_LayoutRemovedWhileOpen_ReleasesBack()
	{
		UseFakes();
		var layout = Render<MainLayout>();
		await layout.InvokeAsync(() => layout.Find("button.vy-menu").ClickAsync(new MouseEventArgs()));
		Assert.NotNull(back.Pressed);

		await DisposeComponentsAsync();

		Assert.Null(back.Pressed);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether the side menu covers the page.
	/// </summary>
	/// <param name="layout">The drawn layout.</param>
	/// <returns><see langword="true"/> when it is open.</returns>
	private static bool IsOpen(IRenderedComponent<MainLayout> layout) => layout.Find("nav.vy-side").ClassList.Contains("vy-side-open");
	#endregion
}
