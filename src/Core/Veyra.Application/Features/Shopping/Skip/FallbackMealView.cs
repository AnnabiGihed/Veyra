namespace Veyra.Application.Features.Shopping.Skip;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows how one meal would change with the stored food only.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Kind">The meal.</param>
/// <param name="CurrentRecipeId">The dish planned now.</param>
/// <param name="CurrentName">The name of the dish planned now.</param>
/// <param name="ProposedRecipeId">The dish the pantry can supply; nothing when none can.</param>
/// <param name="ProposedName">The name of the proposed dish.</param>
public sealed record FallbackMealView(DateOnly Date, MealKind Kind, Guid? CurrentRecipeId, string? CurrentName, Guid? ProposedRecipeId, string? ProposedName);
