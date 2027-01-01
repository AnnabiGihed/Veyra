namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds a line of the person's own.
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="IngredientId">The ingredient, or nothing for free text.</param>
/// <param name="Name">The free text.</param>
/// <param name="Quantity">The amount.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="Aisle">The aisle of free text.</param>
public sealed record AddShoppingLineCommand(Guid Id, Guid? IngredientId, string? Name, decimal Quantity, QuantityUnit Unit, Aisle? Aisle)
	: ICommand<ShoppingListView>;
