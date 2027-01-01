namespace Veyra.Application.Features.Sleep.LogSleep;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records a night once, however often the same operation is submitted.
/// </summary>
/// <param name="Night">The night.</param>
/// <param name="OperationId">The identifier the caller made for this write.</param>
/// <param name="RecordedAtUtc">When the caller recorded it.</param>
public sealed record LogSleepCommand(SleptNight Night, Guid OperationId, DateTimeOffset RecordedAtUtc) : ICommand<SleepLogView>;
