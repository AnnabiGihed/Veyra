namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the substitute chosen for a line.
/// </summary>
/// <param name="IngredientId">The substitute, one of those the line offers.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record ReplaceShoppingLineRequest(
	Guid IngredientId,
	int ExpectedVersion);
