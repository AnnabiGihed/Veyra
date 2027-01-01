namespace Veyra.Application.Features.Meals.Alternatives;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists other recipes for one meal of the week in force.
/// </summary>
/// <param name="Monday">The first day.</param>
/// <param name="StableId">The meal.</param>
public sealed record GetMealAlternativesQuery(DateOnly Monday, Guid StableId) : IQuery<IReadOnlyList<MealSlotView>>;
