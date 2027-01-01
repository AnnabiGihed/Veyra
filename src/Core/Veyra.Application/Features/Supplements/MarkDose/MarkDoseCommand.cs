namespace Veyra.Application.Features.Supplements.MarkDose;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records whether a planned dose was taken.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="Date">The day.</param>
/// <param name="Slot">The time.</param>
/// <param name="Status">What happened.</param>
public sealed record MarkDoseCommand(
	Guid Id,
	DateOnly Date,
	TimeOnly Slot,
	DoseStatus Status) : ICommand;
