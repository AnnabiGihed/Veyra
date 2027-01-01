namespace Veyra.Application.Features.Sleep.ListSleepLogs;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the nights of a range.
/// </summary>
/// <param name="From">The first wake date.</param>
/// <param name="To">The last wake date.</param>
public sealed record ListSleepLogsQuery(DateOnly From, DateOnly To) : IQuery<IReadOnlyList<SleepLogView>>;
