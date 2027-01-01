namespace Veyra.Web.Features.Catalog;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Edits nutrition values.
/// </summary>
public partial class NutrientFields
{
	#region Parameters
	/// <summary>
	/// Gets or sets the edited values.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public NutrientsForm Value { get; set; } = new();
	#endregion
}
