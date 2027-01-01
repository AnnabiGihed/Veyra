namespace Veyra.Application.Features.Shopping.Skip;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Answers a skipped trip. The proposal is not applied.
/// </summary>
/// <param name="List">The closed list.</param>
/// <param name="FallbackMeals">The meals the pantry could supply; empty without the meals and pantry features.</param>
public sealed record SkippedTripView(ShoppingListView List, IReadOnlyList<FallbackMealView> FallbackMeals);
