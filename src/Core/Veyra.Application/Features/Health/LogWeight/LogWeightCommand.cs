namespace Veyra.Application.Features.Health.LogWeight;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Logs a weight.
/// </summary>
/// <param name="Weight">What was measured.</param>
/// <param name="OperationId">The identifier the client gave this action.</param>
/// <param name="RecordedAtUtc">When the client recorded the action.</param>
public sealed record LogWeightCommand(
	WeighIn Weight,
	Guid OperationId,
	DateTimeOffset RecordedAtUtc) : ICommand<WeightView>;
