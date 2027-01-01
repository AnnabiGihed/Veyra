namespace Veyra.Application.Features.Scheduling.DeleteDayOverride;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Returns a date to the usual week.
/// </summary>
/// <param name="Date">The date.</param>
public sealed record DeleteDayOverrideCommand(DateOnly Date) : ICommand;
