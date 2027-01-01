namespace Veyra.Application.Features.Meals.GetPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the week in force.
/// </summary>
/// <param name="Monday">The first day.</param>
public sealed record GetMealPlanQuery(DateOnly Monday) : IQuery<MealPlanView>;
