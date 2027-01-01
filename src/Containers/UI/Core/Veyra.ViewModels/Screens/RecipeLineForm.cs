namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one ingredient amount of an own recipe while it is edited.
/// </summary>
public sealed class RecipeLineForm
{
	#region Properties
	/// <summary>
	/// Gets the catalogue ingredient the line uses.
	/// </summary>
	public required Guid IngredientId { get; init; }

	/// <summary>
	/// Gets the name of the ingredient.
	/// </summary>
	public required string Name { get; init; }

	/// <summary>
	/// Gets the unit of the amount.
	/// </summary>
	public required MeasureUnit Unit { get; init; }

	/// <summary>
	/// Gets or sets the amount.
	/// </summary>
	public decimal? Quantity { get; set; }

	/// <summary>
	/// Gets the saved line, whose other values are kept, or null for a new one.
	/// </summary>
	public RecipeLine? Saved { get; init; }
	#endregion
}
