namespace Veyra.Application.Features.Sleep.GetSleepWeek;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Scheduling;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Compares the planned and logged sleep of a week with the week before.
/// </summary>
/// <param name="Monday">The first day of the week.</param>
public sealed record GetSleepWeekQuery(DateOnly Monday) : IQuery<SleepWeek>;
