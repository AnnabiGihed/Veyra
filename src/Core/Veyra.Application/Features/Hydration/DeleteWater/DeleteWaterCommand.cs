namespace Veyra.Application.Features.Hydration.DeleteWater;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Undoes a drink.
/// </summary>
/// <param name="Id">The drink.</param>
public sealed record DeleteWaterCommand(
	Guid Id) : ICommand;
