namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries one step of a recipe.
/// </summary>
/// <param name="Text">The instruction.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="IsActive">Whether the cook is busy during the step.</param>
public sealed record RecipeStep(
	LocalizedText Text,
	int Minutes,
	bool IsActive);
