namespace Veyra.Application.Features.Scheduling.ListDayOverrides;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the overrides of a range.
/// </summary>
/// <param name="From">The first date.</param>
/// <param name="To">The last date.</param>
public sealed record ListDayOverridesQuery(DateOnly From, DateOnly To) : IQuery<IReadOnlyList<DayOverrideView>>;
