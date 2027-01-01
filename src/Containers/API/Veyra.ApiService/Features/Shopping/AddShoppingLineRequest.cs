namespace Veyra.ApiService.Features.Shopping;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a line of the person.
/// </summary>
public sealed record AddShoppingLineRequest
{
	#region Properties
	/// <summary>
	/// Gets the ingredient; leave empty for free text.
	/// </summary>
	public Guid? IngredientId { get; init; }

	/// <summary>
	/// Gets the free text.
	/// </summary>
	[StringLength(ShoppingList.MaximumNameLength)]
	public string? Name { get; init; }

	/// <summary>
	/// Gets the amount.
	/// </summary>
	public required decimal Quantity { get; init; }

	/// <summary>
	/// Gets the unit of the amount.
	/// </summary>
	public required QuantityUnit Unit { get; init; }

	/// <summary>
	/// Gets the aisle of free text.
	/// </summary>
	public Aisle? Aisle { get; init; }
	#endregion
}
