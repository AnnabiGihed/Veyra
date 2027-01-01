namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a line of the person.
/// </summary>
/// <param name="IngredientId">The ingredient; leave empty for free text.</param>
/// <param name="Name">The free text.</param>
/// <param name="Quantity">The amount.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="Aisle">The shop section the line is listed under.</param>
public sealed record AddShoppingLineRequest(
	Guid? IngredientId,
	string? Name,
	decimal Quantity,
	QuantityUnit Unit,
	Aisle? Aisle);
