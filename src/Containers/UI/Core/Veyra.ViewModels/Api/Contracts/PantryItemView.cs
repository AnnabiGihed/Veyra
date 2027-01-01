namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a stored item.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="IngredientId">The ingredient, or nothing for a free name.</param>
/// <param name="Name">The name in the language of the person.</param>
/// <param name="Quantity">The stored amount.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="ExpiresOn">The last day of use.</param>
/// <param name="Storage">Where it is kept.</param>
/// <param name="Version">The version to send with a change.</param>
public sealed record PantryItemView(
	Guid Id,
	Guid? IngredientId,
	string Name,
	decimal Quantity,
	QuantityUnit Unit,
	DateOnly? ExpiresOn,
	StorageKind Storage,
	int Version);
