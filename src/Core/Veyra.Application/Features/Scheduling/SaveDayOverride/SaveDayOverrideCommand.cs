namespace Veyra.Application.Features.Scheduling.SaveDayOverride;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sets what differs on a date.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="Change">What differs.</param>
public sealed record SaveDayOverrideCommand(DateOnly Date, DayChange Change) : ICommand<DayOverrideView>;
