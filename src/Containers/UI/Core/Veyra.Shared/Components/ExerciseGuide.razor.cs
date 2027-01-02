namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Guides;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Explains an exercise over the screen it was asked from, so that a running workout or an unsaved routine
///               stays as it is.
/// </summary>
public sealed partial class ExerciseGuide
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the explanations.
	/// </summary>
	[Inject]
	private ExerciseGuides Guides { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the exercises, of which one is explained.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public ExerciseChooser Chooser { get; set; } = default!; // Required, so every parent sets it.

	/// <summary>
	/// Gets or sets the callback that closes the guide.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public EventCallback Closed { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// Takes the focus when the guide opens.
	/// </summary>
	private ElementReference closeButton;

	/// <summary>
	/// The exercise that was explained at the last redraw.
	/// </summary>
	private string? shown;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the last time the person did the exercise, or <see langword="null"/>.
	/// </summary>
	private LastExerciseView? Last =>
		Chooser.Find(Chooser.Explained) is { } exercise ? Chooser.FindLast(exercise.Code, null, exercise.Measure) : null;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		var isOpened = Chooser.Explained is not null && !string.Equals(shown, Chooser.Explained, StringComparison.Ordinal);
		shown = Chooser.Explained;
		if (isOpened)
		{
			await closeButton.FocusAsync();
		}
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Closes the guide with the Escape key.
	/// </summary>
	/// <param name="arguments">The pressed key.</param>
	/// <returns>A task that completes when the key was handled.</returns>
	private Task OnKeyDown(KeyboardEventArgs arguments) =>
		string.Equals(arguments.Key, "Escape", StringComparison.Ordinal) ? Closed.InvokeAsync() : Task.CompletedTask;
	#endregion
}
