namespace Veyra.Application.Features.Health.DeleteWeight;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes a weight.
/// </summary>
/// <param name="Id">The entry.</param>
public sealed record DeleteWeightCommand(
	Guid Id) : ICommand;
