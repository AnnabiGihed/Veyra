namespace Veyra.Application.Features.Hydration.AddWater;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Logs a drink, safely repeatable by a device that was offline.
/// </summary>
/// <param name="Drink">The drink.</param>
/// <param name="OperationId">The identifier of the action on the device.</param>
/// <param name="RecordedAtUtc">When the device recorded it.</param>
public sealed record AddWaterCommand(
	WaterDrink Drink,
	Guid OperationId,
	DateTimeOffset RecordedAtUtc) : ICommand<AddedWater>;
