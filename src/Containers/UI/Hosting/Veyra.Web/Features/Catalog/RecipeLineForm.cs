namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one ingredient line of a recipe while staff edit it.
/// </summary>
public sealed class RecipeLineForm
{
	#region Properties
	/// <summary>
	/// Gets or sets the ingredient.
	/// </summary>
	public Guid? IngredientId { get; set; }

	/// <summary>
	/// Gets or sets the quantity.
	/// </summary>
	public decimal? Quantity { get; set; }

	/// <summary>
	/// Gets or sets the unit.
	/// </summary>
	public MeasureUnit Unit { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the recipe works without it.
	/// </summary>
	public bool IsOptional { get; set; }

	/// <summary>
	/// Gets or sets the ingredients that may replace it.
	/// </summary>
	public IEnumerable<Guid> SubstituteIds { get; set; } = [];
	#endregion
}
