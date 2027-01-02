namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Chooses several exercises at once over the screen they are added to, in the order they are tapped.
/// </summary>
public sealed partial class ExerciseSelection
{
	#region Parameters
	/// <summary>
	/// Gets or sets the exercises with the chosen filters.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public ExerciseChooser Chooser { get; set; } = default!; // Required, so every parent sets it.

	/// <summary>
	/// Gets or sets the callback for the chosen exercises, which also closes the selection.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public EventCallback<IReadOnlyList<DraftExercise>> Added { get; set; }

	/// <summary>
	/// Gets or sets the callback that closes the selection without adding anything.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public EventCallback Closed { get; set; }

	/// <summary>
	/// Gets or sets the callback that opens the guide of an exercise.
	/// </summary>
	[Parameter]
	public EventCallback<string> Explained { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The tapped exercises, in order.
	/// </summary>
	private readonly List<ExerciseView> chosen = [];

	/// <summary>
	/// Takes the focus when the selection opens. The search field would bring the keyboard up over the list.
	/// </summary>
	private ElementReference closeButton;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnInitialized()
	{
		Chooser.Term = string.Empty;
		Chooser.OwnName = string.Empty;
	}

	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		if (firstRender)
		{
			await closeButton.FocusAsync();
		}
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Chooses an exercise, or takes it back.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	private void Toggle(ExerciseView exercise)
	{
		if (!chosen.Remove(exercise))
		{
			chosen.Add(exercise);
		}
	}

	/// <summary>
	/// Hands the chosen exercises on, and after them the one the person named.
	/// </summary>
	/// <returns>A task that completes when the parent added them.</returns>
	private Task AddAsync()
	{
		IEnumerable<DraftExercise> exercises = chosen.Select(Chooser.Prepare);
		return Added.InvokeAsync(Chooser.PrepareOwn() is { } own ? [.. exercises, own] : [.. exercises]);
	}

	/// <summary>
	/// Closes the selection with the Escape key.
	/// </summary>
	/// <param name="arguments">The pressed key.</param>
	/// <returns>A task that completes when the key was handled.</returns>
	private Task OnKeyDownAsync(KeyboardEventArgs arguments) =>
		string.Equals(arguments.Key, "Escape", StringComparison.Ordinal) ? Closed.InvokeAsync() : Task.CompletedTask;
	#endregion
}
