namespace Veyra.Application.Features.FoodTracking.Week;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads one week of eating.
/// </summary>
/// <param name="Monday">The first day.</param>
public sealed record GetFoodWeekQuery(DateOnly Monday) : IQuery<FoodWeekView>;
