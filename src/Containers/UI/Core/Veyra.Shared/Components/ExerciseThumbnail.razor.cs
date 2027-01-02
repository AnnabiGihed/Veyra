namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows a small drawing of an exercise, or a symbol for one without a drawing.
/// </summary>
public sealed partial class ExerciseThumbnail
{
	#region Injected Services
	/// <summary>
	/// Gets or sets what is known about the exercises.
	/// </summary>
	[Inject]
	private ExerciseGuides Guides { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the identifier of the exercise, or <see langword="null"/> for one the person named.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string? Code { get; set; }
	#endregion
}
