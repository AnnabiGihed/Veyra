namespace Veyra.Application.Features.Pantry.SaveItem;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds a stored item, or replaces one.
/// </summary>
/// <param name="Id">The item to replace, or nothing to add one.</param>
/// <param name="Details">The item.</param>
/// <param name="ExpectedVersion">The version that was read; only for a replacement.</param>
public sealed record SavePantryItemCommand(Guid? Id, PantryItemDetails Details, int? ExpectedVersion) : ICommand<PantryItemView>;
