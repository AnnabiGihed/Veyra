namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows how an exercise looks: the start as a small picture, or the start and the end in turn.
/// </summary>
public sealed partial class ExerciseDrawing
{
	#region Parameters
	/// <summary>
	/// Gets or sets the name the two drawings share.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets a value indicating whether the movement is shown.
	/// </summary>
	[Parameter]
	public bool IsMoving { get; set; }
	#endregion

	#region Private Helpers
	/// <summary>
	/// Uses a drawing as a mask, so that it takes the colour of the text in light and dark.
	/// </summary>
	/// <param name="pose">1 for the start of the movement, 2 for the end.</param>
	/// <returns>The style.</returns>
	private string Mask(int pose)
	{
		var file = $"url('_content/Veyra.Shared/drawings/{Name}-{pose}.svg')";
		return $"-webkit-mask-image:{file};mask-image:{file}";
	}
	#endregion
}
