namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Draws the front and the back of a body and colours the muscles an exercise works.
/// </summary>
public sealed partial class BodyMap
{
	#region Static Instances
	/// <summary>
	/// The two drawn bodies and where the middle of each is.
	/// </summary>
	private static readonly (BodySide Side, int Center)[] Views = [(BodySide.Front, 55), (BodySide.Back, 165)];

	/// <summary>
	/// The two halves of a body. The shapes describe one; the other is its mirror image.
	/// </summary>
	private static readonly int[] Halves = [1, -1];
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the muscles the exercise is done for.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public IReadOnlyList<Muscle> Main { get; set; } = [];

	/// <summary>
	/// Gets or sets the muscles that help.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public IReadOnlyList<Muscle> Supporting { get; set; } = [];
	#endregion

	#region Private Helpers
	/// <summary>
	/// Chooses the colour of a muscle.
	/// </summary>
	/// <param name="muscle">The muscle.</param>
	/// <returns>The class.</returns>
	private string ClassOf(Muscle muscle)
	{
		if (Main.Contains(muscle))
		{
			return "vy-muscle vy-muscle-main";
		}

		return Supporting.Contains(muscle) ? "vy-muscle vy-muscle-supporting" : "vy-muscle";
	}
	#endregion
}
