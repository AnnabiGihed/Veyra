namespace Veyra.Application.Features.FoodTracking.DeleteEntry;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes an entry.
/// </summary>
/// <param name="Id">The entry.</param>
public sealed record DeleteFoodEntryCommand(Guid Id) : ICommand;
