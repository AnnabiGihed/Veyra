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
		new("activity/gym", "Gym.Title", "fitness_center", IsInBar: false, IsInDemo: false),
		new("supplements", "Nav.Supplements", "medication", IsInBar: false, IsInDemo: false),
		new("profile", "Nav.Profile", "person", IsInBar: false, IsInDemo: false),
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
	/// Gets or sets the phone's Back button, which leaves the app from Today.
	/// </summary>
	[Inject]
	private IBackButton BackButton { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Fields
	/// <summary>
	/// The screens that led to the current one.
	/// </summary>
	private readonly ScreenTrail trail = new();

	/// <summary>
	/// The address Back is going to. A screen with unsaved changes can hold that navigation, and then stays on the trail.
	/// </summary>
	private string? goingBackTo;

	/// <summary>
	/// The section that was chosen in the navigation. Its trail starts when the screen has changed, for the same reason.
	/// </summary>
	private string? openingSection;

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

	/// <summary>
	/// Gets the section the screen shown belongs to, or <see langword="null"/>. The longest address wins, so that the gym is
	/// a section of its own within the activity.
	/// </summary>
	private Destination? CurrentSection => Destinations.Where(Covers).MaxBy(destination => destination.Path.Length);

	/// <summary>
	/// Gets the address shown, without its query.
	/// </summary>
	private string CurrentPath => Navigation.ToBaseRelativePath(Navigation.Uri).Split('?')[0].Split('#')[0].TrimEnd('/');
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnInitialized()
	{
		Words.Changed += OnLanguageChanged;
		Navigation.LocationChanged += OnLocationChanged;
		trail.Follow(CurrentPath);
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
	/// Closes the menu and marks the section of the new address.
	/// </summary>
	/// <param name="sender">The navigation; not used.</param>
	/// <param name="arguments">The new address; not used.</param>
	private void OnLocationChanged(object? sender, LocationChangedEventArgs arguments)
	{
		isMenuOpen = false;
		if (string.Equals(goingBackTo, CurrentPath, StringComparison.Ordinal))
		{
			trail.Leave();
		}

		if (string.Equals(openingSection, CurrentPath, StringComparison.Ordinal))
		{
			trail.Restart();
		}

		goingBackTo = null;
		openingSection = null;
		trail.Follow(CurrentPath);
		_ = InvokeAsync(StateHasChanged);
	}

	/// <summary>
	/// Opens a section. The link itself is not followed, so that the trail knows this was the navigation and not a link on
	/// the screen.
	/// </summary>
	/// <param name="destination">The section.</param>
	private void Open(Destination destination)
	{
		isMenuOpen = false;
		if (string.Equals(destination.Path, CurrentPath, StringComparison.Ordinal))
		{
			trail.Restart();
			trail.Follow(destination.Path);
			return;
		}

		openingSection = destination.Path;
		Navigation.NavigateTo(destination.Path);
	}

	/// <summary>
	/// Goes back to where the person came from, and leaves the app from Today.
	/// </summary>
	private void GoBack()
	{
		var section = CurrentSection?.Path ?? string.Empty;
		if (trail.FindPrevious(section) is { } previous)
		{
			goingBackTo = previous;
			openingSection = null;
			Navigation.NavigateTo(previous, replace: true);
			return;
		}

		BackButton.LeaveApp();
	}

	/// <summary>
	/// Opens the menu and moves the focus into it.
	/// </summary>
	/// <returns>A task that completes when the focus moved.</returns>
	private async Task OpenAsync()
	{
		isMenuOpen = true;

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
		isMenuOpen = false;
		await Task.Yield();
		await menuButton.FocusAsync();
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
	/// Tells whether a section is marked as the one shown.
	/// </summary>
	/// <param name="destination">The section.</param>
	/// <returns><see langword="true"/> for one section at most.</returns>
	private bool IsCurrent(Destination destination) => destination == CurrentSection;

	/// <summary>
	/// Tells whether the address shown lies within a section.
	/// </summary>
	/// <param name="destination">The section.</param>
	/// <returns><see langword="true"/> when the address is the section, a screen under it or one of its parts.</returns>
	private bool Covers(Destination destination)
	{
		var first = CurrentPath.Split('/')[0];
		return string.Equals(CurrentPath, destination.Path, StringComparison.OrdinalIgnoreCase)
			|| (destination.Path.Length > 0 && CurrentPath.StartsWith($"{destination.Path}/", StringComparison.OrdinalIgnoreCase))
			|| destination.Children.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(first, StringComparer.OrdinalIgnoreCase);
	}
	#endregion
}
