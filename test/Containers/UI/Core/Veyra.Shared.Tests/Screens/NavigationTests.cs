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
/// Purpose     : Checks the bar and the side menu: what they mark as current, how the menu opens and
///               closes, and where the phone's Back leads.
/// </summary>
public sealed class NavigationTests : AppContext
{
	#region Fields
	/// <summary>
	/// The phone's Back button, which the layout always answers and an open menu before it.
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
	/// The gym is a section of its own, so its screens mark only the gym and not the activity around it.
	/// </summary>
	/// <param name="path">The address shown.</param>
	/// <param name="section">The marked section.</param>
	[Theory]
	[InlineData("activity", "activity")]
	[InlineData("activity/gym", "activity/gym")]
	[InlineData("activity/gym/routines/new", "activity/gym")]
	public void Menu_GymScreen_MarksGymOnly(string path, string section)
	{
		UseFakes();
		Services.GetRequiredService<NavigationManager>().NavigateTo(path);

		var layout = Render<MainLayout>();

		Assert.Equal(section, Assert.Single(layout.FindAll("nav.vy-side [aria-current]")).GetAttribute("href"));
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
		Assert.Equal(14, layout.FindAll("nav.vy-side a").Count);
		Assert.Equal("true", layout.Find("button.vy-menu").GetAttribute("aria-expanded"));
		Assert.True(layout.Find("div.vy-page").HasAttribute("inert"));

		await layout.InvokeAsync(() => Services.GetRequiredService<NavigationManager>().NavigateTo("water"));

		await layout.WaitForAssertionAsync(() => Assert.False(IsOpen(layout)));
		Assert.Equal(1, back.Answers);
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
		Assert.Equal(1, back.Answers);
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
		Assert.Equal(1, back.Answers);
	}

	/// <summary>
	/// Back closes the open menu and stays on the screen.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Back_MenuOpen_ClosesIt()
	{
		UseFakes();
		var layout = Render<MainLayout>();
		await layout.InvokeAsync(() => layout.Find("button.vy-menu").ClickAsync(new MouseEventArgs()));

		await layout.InvokeAsync(back.Press);

		await layout.WaitForAssertionAsync(() => Assert.False(IsOpen(layout)));
		Assert.Equal(1, back.Answers);
		Assert.False(back.HasLeft);
	}

	/// <summary>
	/// A screen that holds Back, to ask about unsaved changes, stays on the way back: the next Back leads to the same place.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Back_HeldByScreen_LeadsToSamePlaceNextTime()
	{
		UseFakes();
		var navigation = Services.GetRequiredService<NavigationManager>();
		navigation.NavigateTo("activity");
		var layout = Render<MainLayout>();
		await layout.InvokeAsync(() => navigation.NavigateTo("activity/gym"));
		await layout.InvokeAsync(() => navigation.NavigateTo("activity/gym/routines/new"));

		using (navigation.RegisterLocationChangingHandler(context =>
		{
			context.PreventNavigation();
			return ValueTask.CompletedTask;
		}))
		{
			await layout.InvokeAsync(back.Press);
			await layout.InvokeAsync(() => layout.Find("div.vy-bar a[href=meals]").ClickAsync(new MouseEventArgs()));
			Assert.EndsWith("routines/new", navigation.Uri, StringComparison.Ordinal);
		}

		await layout.InvokeAsync(back.Press);
		Assert.EndsWith("activity/gym", navigation.Uri, StringComparison.Ordinal);
		await layout.InvokeAsync(back.Press);
		Assert.EndsWith("activity", navigation.Uri, StringComparison.Ordinal);
	}

	/// <summary>
	/// A layout that goes away with its menu open, such as at sign-out, does not keep Back.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Back_LayoutRemovedWhileMenuOpen_IsReleased()
	{
		UseFakes();
		var layout = Render<MainLayout>();
		await layout.InvokeAsync(() => layout.Find("button.vy-menu").ClickAsync(new MouseEventArgs()));

		await DisposeComponentsAsync();

		Assert.Equal(0, back.Answers);
	}

	/// <summary>
	/// Back on Today leaves the app.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Back_OnToday_LeavesTheApp()
	{
		UseFakes();
		var layout = Render<MainLayout>();

		await layout.InvokeAsync(back.Press);

		Assert.True(back.HasLeft);
	}

	/// <summary>
	/// From a part of a section that was opened directly, Back leads to the section, then to Today, then out of the app.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Back_PartOpenedDirectly_LeadsToSectionThenToday()
	{
		UseFakes();
		var navigation = Services.GetRequiredService<NavigationManager>();
		navigation.NavigateTo("shopping/preferences");
		var layout = Render<MainLayout>();

		await layout.InvokeAsync(back.Press);
		Assert.EndsWith("/shopping", navigation.Uri, StringComparison.Ordinal);
		await layout.InvokeAsync(back.Press);
		Assert.Equal(navigation.BaseUri, navigation.Uri);
		await layout.InvokeAsync(back.Press);

		Assert.True(back.HasLeft);
	}

	/// <summary>
	/// However many sections were opened from the bar, Back leads to Today and then out of the app.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Back_AfterSectionsFromTheBar_LeadsToToday()
	{
		UseFakes();
		var navigation = Services.GetRequiredService<NavigationManager>();
		var layout = Render<MainLayout>();
		await layout.InvokeAsync(() => layout.Find("div.vy-bar a[href=meals]").ClickAsync(new MouseEventArgs()));
		await layout.InvokeAsync(() => layout.Find("div.vy-bar a[href=shopping]").ClickAsync(new MouseEventArgs()));

		await layout.InvokeAsync(back.Press);

		Assert.Equal(navigation.BaseUri, navigation.Uri);
		Assert.False(back.HasLeft);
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
