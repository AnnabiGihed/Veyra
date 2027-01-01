namespace Veyra.Web.Features.Layout;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Frames the pages of staff and opens and closes their navigation: open beside the page on a wide window,
///               closed until asked for on a narrow one.
/// </summary>
public sealed partial class MainLayout : IDisposable
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the navigation of the page.
	/// </summary>
	[Inject]
	private NavigationManager Navigation { get; set; } = default!; // Set by the framework before any lifecycle method.
	#endregion

	#region Fields
	/// <summary>
	/// Whether the navigation shows. The sidebar corrects it as soon as it knows the width of the window.
	/// </summary>
	private bool isMenuOpen = true;

	/// <summary>
	/// Whether the window is too narrow to keep the navigation beside the page.
	/// </summary>
	private bool isNarrow;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnInitialized() => Navigation.LocationChanged += OnLocationChanged;
	#endregion

	#region Event Handlers
	/// <summary>
	/// Opens or closes the navigation.
	/// </summary>
	private void ToggleMenu() => isMenuOpen = !isMenuOpen;

	/// <summary>
	/// Takes over what the sidebar decided for the width of the window.
	/// </summary>
	/// <param name="isOpen">Whether the window is wide enough to show the navigation.</param>
	private void FollowWidth(bool isOpen)
	{
		isNarrow = !isOpen;
		isMenuOpen = isOpen;
	}

	/// <summary>
	/// Uncovers the chosen page on a narrow window.
	/// </summary>
	/// <param name="sender">The navigation.</param>
	/// <param name="args">The new address.</param>
	private void OnLocationChanged(object? sender, LocationChangedEventArgs args)
	{
		if (isNarrow && isMenuOpen)
		{
			isMenuOpen = false;
			_ = InvokeAsync(StateHasChanged);
		}
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => Navigation.LocationChanged -= OnLocationChanged;
	#endregion
}
