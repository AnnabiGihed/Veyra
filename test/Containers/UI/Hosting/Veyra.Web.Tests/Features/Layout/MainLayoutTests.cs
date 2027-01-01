namespace Veyra.Web.Tests.Features.Layout;

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Radzen.Blazor;
using Veyra.Web.Features.Layout;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the menu button that opens and closes the navigation.
/// </summary>
public sealed class MainLayoutTests : PageTest
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="MainLayoutTests"/> class.
	/// </summary>
	public MainLayoutTests() => Services.AddSingleton<AntiforgeryStateProvider, NoAntiforgery>();
	#endregion

	#region Menu Tests
	/// <summary>
	/// The button has a name, says whether the navigation is open and opens and closes it.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task MenuButton_Clicked_OpensAndClosesTheNavigation()
	{
		var cut = Render<MainLayout>();
		await NarrowAsync(cut);
		AssertNavigation(cut, isOpen: false);

		await cut.Find("button[aria-label=Menu]").ClickAsync(new());

		AssertNavigation(cut, isOpen: true);

		await cut.Find("button[aria-label=Menu]").ClickAsync(new());

		AssertNavigation(cut, isOpen: false);
	}

	/// <summary>
	/// On a narrow window the navigation closes once a page was chosen.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Navigation_OnANarrowWindow_ClosesTheMenu()
	{
		var cut = Render<MainLayout>();
		await NarrowAsync(cut);
		await cut.Find("button[aria-label=Menu]").ClickAsync(new());

		await cut.InvokeAsync(() => Services.GetRequiredService<NavigationManager>().NavigateTo("/foods"));

		await cut.WaitForAssertionAsync(() => AssertNavigation(cut, isOpen: false));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reports a narrow window, as the sidebar does.
	/// </summary>
	/// <param name="cut">The layout.</param>
	/// <returns>A task that completes when the layout heard it.</returns>
	private static Task NarrowAsync(IRenderedComponent<MainLayout> cut) =>
		cut.InvokeAsync(() => cut.FindComponent<RadzenSidebar>().Instance.ExpandedChanged.InvokeAsync(false));

	/// <summary>
	/// Checks the state of the button and of the sidebar.
	/// </summary>
	/// <param name="cut">The layout.</param>
	/// <param name="isOpen">Whether the navigation is open.</param>
	private static void AssertNavigation(IRenderedComponent<MainLayout> cut, bool isOpen)
	{
		Assert.Equal(isOpen ? "true" : "false", cut.Find("button[aria-label=Menu]").GetAttribute("aria-expanded"));
		Assert.Equal(isOpen, cut.FindComponent<RadzenSidebar>().Instance.Expanded);
	}
	#endregion
}
