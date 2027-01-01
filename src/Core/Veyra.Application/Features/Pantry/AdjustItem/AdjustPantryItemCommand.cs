namespace Veyra.Application.Features.Pantry.AdjustItem;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds or removes a quantity of a stored item.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="Delta">The change.</param>
/// <param name="Reason">Why.</param>
public sealed record AdjustPantryItemCommand(Guid Id, decimal Delta, AdjustmentReason Reason) : ICommand<PantryItemView>;
