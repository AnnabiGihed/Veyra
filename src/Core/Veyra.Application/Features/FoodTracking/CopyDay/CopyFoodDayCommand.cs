namespace Veyra.Application.Features.FoodTracking.CopyDay;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Copies the food of one day onto another, with the values frozen then.
/// </summary>
/// <param name="Copy">What to copy.</param>
/// <param name="OperationId">The identifier the client gave this action.</param>
/// <param name="RecordedAtUtc">When the client recorded the action.</param>
public sealed record CopyFoodDayCommand(DayCopy Copy, Guid OperationId, DateTimeOffset RecordedAtUtc) : ICommand<CopiedDayView>;
