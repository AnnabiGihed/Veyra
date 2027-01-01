namespace Veyra.Application.Features.FoodTracking.Day;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads one day of eating.
/// </summary>
/// <param name="Date">The day.</param>
public sealed record GetFoodDayQuery(DateOnly Date) : IQuery<DaySummaryView>;
