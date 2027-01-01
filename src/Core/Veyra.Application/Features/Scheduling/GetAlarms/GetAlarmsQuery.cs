namespace Veyra.Application.Features.Scheduling.GetAlarms;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the alarms that are still to ring.
/// </summary>
public sealed record GetAlarmsQuery() : IQuery<AlarmSchedule>;
