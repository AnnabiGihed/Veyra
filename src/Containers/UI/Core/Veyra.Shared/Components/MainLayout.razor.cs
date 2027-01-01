namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Frames every screen with the status banner and the bottom navigation; the demo offers only what it has
///              content for.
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
		new("sleep", "Nav.Bar.Sleep", "bedtime", IsInBar: true, IsInDemo: false, "routines checklist schedule"),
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
	#endregion

	#region Fields
	/// <summary>
	/// Tells whether the sections behind "More" are shown.
	/// </summary>
	private bool isMoreOpen;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the sections of the bottom bar.
	/// </summary>
	private IEnumerable<Destination> Bar => Offered.Where(destination => destination.IsInBar);

	/// <summary>
	/// Gets the sections behind "More".
	/// </summary>
	private IEnumerable<Destination> More => Offered.Where(destination => !destination.IsInBar);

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
	/// Closes "More" and marks the section of the new address.
	/// </summary>
	/// <param name="sender">The navigation; not used.</param>
	/// <param name="arguments">The new address; not used.</param>
	private void OnLocationChanged(object? sender, LocationChangedEventArgs arguments)
	{
		isMoreOpen = false;
		_ = InvokeAsync(StateHasChanged);
	}

	/// <summary>
	/// Opens or closes "More".
	/// </summary>
	private void Toggle() => isMoreOpen = !isMoreOpen;

	/// <summary>
	/// Closes "More", also when the chosen section is the one already shown.
	/// </summary>
	private void Close() => isMoreOpen = false;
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
