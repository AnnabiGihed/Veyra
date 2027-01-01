namespace Veyra.Application.Features.FoodTracking.LogFood;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Logs something eaten.
/// </summary>
/// <param name="Food">What was eaten.</param>
/// <param name="OperationId">The identifier the client gave this action.</param>
/// <param name="RecordedAtUtc">When the client recorded the action.</param>
public sealed record LogFoodCommand(LoggedFood Food, Guid OperationId, DateTimeOffset RecordedAtUtc) : ICommand<FoodEntryView>;
