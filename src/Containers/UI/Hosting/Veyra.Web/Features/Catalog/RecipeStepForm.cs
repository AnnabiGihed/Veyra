namespace Veyra.Web.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one step of a recipe while staff edit it.
/// </summary>
public sealed class RecipeStepForm
{
	#region Properties
	/// <summary>
	/// Gets the instruction.
	/// </summary>
	public LocalizedTextForm Text { get; init; } = new();

	/// <summary>
	/// Gets or sets the duration in minutes.
	/// </summary>
	public int Minutes { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the cook is busy during the step.
	/// </summary>
	public bool IsActive { get; set; } = true;
	#endregion
}
