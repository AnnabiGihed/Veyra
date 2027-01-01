namespace Veyra.Application.Features.Hydration.GetHydrationWeek;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the water of a week.
/// </summary>
/// <param name="Monday">The first day of the week.</param>
public sealed record GetHydrationWeekQuery(
	DateOnly Monday) : IQuery<IReadOnlyList<WaterDayTotal>>;
