namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Draws the loading, empty, offline, feature-off and failure states that every screen shares.
/// </summary>
public partial class ScreenFrame
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the words of the app.
	/// </summary>
	[Inject]
	private ILocalizer Words { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the screen's view model.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public ScreenViewModel Model { get; set; } = default!; // Required by every caller.

	/// <summary>
	/// Gets or sets the heading.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Title { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the line under the heading, or <see langword="null"/> for none.
	/// </summary>
	[Parameter]
	public string? Subtitle { get; set; }

	/// <summary>
	/// Gets or sets the address of the screen this one belongs to, or <see langword="null"/> when it stands on its own; the
	/// heading then has a way back.
	/// </summary>
	[Parameter]
	public string? Parent { get; set; }

	/// <summary>
	/// Gets or sets the text of the empty state.
	/// </summary>
	[Parameter]
	public string EmptyText { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets what the empty state offers.
	/// </summary>
	[Parameter]
	public RenderFragment? Empty { get; set; }

	/// <summary>
	/// Gets or sets what is shown once the data is there.
	/// </summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the content also shows when empty, such as a form to add the first item.
	/// </summary>
	[Parameter]
	public bool AlwaysShowContent { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the content also shows when nothing could be read, for entries that work
	/// without a connection.
	/// </summary>
	[Parameter]
	public bool ShowsContentOnFailure { get; set; }
	#endregion

	#region Event Handlers
	/// <summary>
	/// Reads the data again after a failure.
	/// </summary>
	/// <returns>A task that completes when the screen has been read again.</returns>
	private Task ReloadAsync() => Model.LoadAsync(CancellationToken.None);
	#endregion
}
