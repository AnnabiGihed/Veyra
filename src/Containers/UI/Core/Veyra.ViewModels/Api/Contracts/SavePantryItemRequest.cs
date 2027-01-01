namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a stored item.
/// </summary>
/// <param name="IngredientId">The ingredient; leave empty for a free name.</param>
/// <param name="Name">The free name.</param>
/// <param name="Quantity">The stored amount.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="ExpiresOn">The last day of use.</param>
/// <param name="Storage">Where it is kept.</param>
/// <param name="ExpectedVersion">The version that was read; needed to replace an item.</param>
public sealed record SavePantryItemRequest(
	Guid? IngredientId,
	string? Name,
	decimal Quantity,
	QuantityUnit Unit,
	DateOnly? ExpiresOn,
	StorageKind Storage,
	int? ExpectedVersion);
