namespace Veyra.Application.Features.Meals.Unavailable;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Replaces the ingredients that are not to be had and replans the meals that need them.
/// </summary>
/// <param name="IngredientIds">The ingredients.</param>
public sealed record SetUnavailableIngredientsCommand(IReadOnlyList<Guid> IngredientIds) : ICommand<UnavailableIngredientsView>;
