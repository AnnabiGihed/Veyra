namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Frames every screen with the side menu, the status banner and the bar of daily sections; the demo offers
///              only what it has content for.
/// </summary>
public sealed partial class MainLayout : IDisposable
{
	#region Static Instances
	/// <summary>
	/// The sections in the order they are offered.
	/// </summary>
	private static readonly Destination[] Destinations =
	[
		new(string.Empty, "Nav.Today", "today", IsInBar: true, IsInDemo: true),
		new("sleep", "Nav.Sleep", "bedtime", IsInBar: true, IsInDemo: false, "routines checklist schedule", "Nav.Bar.Sleep"),
		new("meals", "Nav.Meals", "restaurant", IsInBar: true, IsInDemo: true),
		new("shopping", "Nav.Shopping", "shopping_cart", IsInBar: true, IsInDemo: true),
		new("alarms", "Nav.Alarms", "alarm", IsInBar: false, IsInDemo: false),
		new("water", "Nav.Water", "water_drop", IsInBar: false, IsInDemo: false),
		new("food", "Nav.Food", "menu_book", IsInBar: false, IsInDemo: false),
		new("pantry", "Nav.Pantry", "kitchen", IsInBar: false, IsInDemo: false),
		new("health", "Nav.Health", "favorite", IsInBar: false, IsInDemo: false),
		new("activity", "Nav.Activity", "directions_walk", IsInBar: false, IsInDemo: false),
		new("supplements", "Nav.Supplements", "medication", IsInBar: false, IsInDemo: false),
		new("settings", "Nav.Settings", "settings", IsInBar: false, IsInDemo: false),
	];
	#endregion

	#region Injected Services
	/// <summary>
	/// Gets or sets the source of every text shown, in the chosen language.
	/// </summary>
	[Inject]
	private ILocalizer Words { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets who is signed in; the navigation differs for the demo.
	/// </summary>
	[Inject]
	private ISessionManager Sessions { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets the address shown, from which the current section is marked.
	/// </summary>
	[Inject]
	private NavigationManager Navigation { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets the phone's Back button, which closes the open menu.
	/// </summary>
	[Inject]
	private IBackButton BackButton { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Fields
	/// <summary>
	/// Tells whether the side menu is open on a narrow window; a wide one always shows it.
	/// </summary>
	private bool isMenuOpen;

	/// <summary>
	/// The button that closes the menu, which takes the focus when the menu opens.
	/// </summary>
	private ElementReference closeButton;

	/// <summary>
	/// The button that opens the menu, which gets the focus back when the menu closes.
	/// </summary>
	private ElementReference menuButton;

	/// <summary>
	/// Holds Back while the menu is open.
	/// </summary>
	private IDisposable? interceptedBack;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the sections of the bottom bar.
	/// </summary>
	private IEnumerable<Destination> Bar => Offered.Where(destination => destination.IsInBar);

	/// <summary>
	/// Gets the sections offered now.
	/// </summary>
	private IEnumerable<Destination> Offered =>
		Destinations.Where(destination => destination.IsInDemo || Sessions.State != SessionState.Demo);
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnInitialized()
	{
		Words.Changed += OnLanguageChanged;
		Navigation.LocationChanged += OnLocationChanged;
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		Words.Changed -= OnLanguageChanged;
		Navigation.LocationChanged -= OnLocationChanged;
		interceptedBack?.Dispose();
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Redraws the navigation so that it is worded in the newly chosen language.
	/// </summary>
	/// <param name="sender">The localizer whose language changed; not used.</param>
	/// <param name="arguments">Empty; not used.</param>
	private void OnLanguageChanged(object? sender, EventArgs arguments) => _ = InvokeAsync(StateHasChanged);

	/// <summary>
	/// Closes the menu and marks the section of the new address.
	/// </summary>
	/// <param name="sender">The navigation; not used.</param>
	/// <param name="arguments">The new address; not used.</param>
	private void OnLocationChanged(object? sender, LocationChangedEventArgs arguments)
	{
		Leave();
		_ = InvokeAsync(StateHasChanged);
	}

	/// <summary>
	/// Opens the menu and moves the focus into it.
	/// </summary>
	/// <returns>A task that completes when the focus moved.</returns>
	private async Task OpenAsync()
	{
		isMenuOpen = true;
		interceptedBack ??= BackButton.Intercept(OnBack);

		// The menu is drawn while this method waits; a hidden element cannot take the focus.
		await Task.Yield();
		await closeButton.FocusAsync();
	}

	/// <summary>
	/// Closes the menu and gives the focus back to the button that opened it.
	/// </summary>
	/// <returns>A task that completes when the focus moved.</returns>
	private async Task CloseAsync()
	{
		Leave();
		await Task.Yield();
		await menuButton.FocusAsync();
	}

	/// <summary>
	/// Closes the menu on Back. The phone calls this, not the page, so the page is redrawn here.
	/// </summary>
	private void OnBack() => _ = InvokeAsync(() =>
	{
		var closing = CloseAsync();
		StateHasChanged();
		return closing;
	});

	/// <summary>
	/// Closes the menu and gives Back its usual effect again; also used for a section that is already shown.
	/// </summary>
	private void Leave()
	{
		isMenuOpen = false;
		interceptedBack?.Dispose();
		interceptedBack = null;
	}

	/// <summary>
	/// Closes the open menu on Escape.
	/// </summary>
	/// <param name="arguments">The key pressed.</param>
	/// <returns>A task that completes when the key was handled.</returns>
	private Task OnKeyDown(KeyboardEventArgs arguments) =>
		isMenuOpen && string.Equals(arguments.Key, "Escape", StringComparison.Ordinal) ? CloseAsync() : Task.CompletedTask;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether the screen shown belongs to a section.
	/// </summary>
	/// <param name="destination">The section.</param>
	/// <returns><see langword="true"/> when the first segment of the address is the section or one of its parts.</returns>
	private bool IsCurrent(Destination destination)
	{
		var first = Navigation.ToBaseRelativePath(Navigation.Uri).Split('/', '?', '#')[0];
		return string.Equals(first, destination.Path, StringComparison.OrdinalIgnoreCase)
			|| destination.Children.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(first, StringComparer.OrdinalIgnoreCase);
	}
	#endregion
}
