namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists what is not to be had.
/// </summary>
/// <param name="IngredientIds">The ingredients; an empty list clears it.</param>
public sealed record UnavailableIngredientsRequest(
	IReadOnlyList<Guid> IngredientIds);
