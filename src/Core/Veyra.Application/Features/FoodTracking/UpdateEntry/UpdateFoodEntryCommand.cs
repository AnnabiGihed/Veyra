namespace Veyra.Application.Features.FoodTracking.UpdateEntry;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes the amount of an entry.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="Quantity">The new amount.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record UpdateFoodEntryCommand(Guid Id, decimal Quantity, int ExpectedVersion) : ICommand<FoodEntryView>;
