namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a new or changed ingredient.
/// </summary>
/// <param name="Details">The content.</param>
/// <param name="ExpectedVersion">The version the change builds on; none for a new record.</param>
public sealed record SaveIngredientRequest(
	IngredientDetails Details,
	int? ExpectedVersion);
