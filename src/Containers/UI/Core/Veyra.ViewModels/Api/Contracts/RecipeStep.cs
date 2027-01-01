namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes one preparation step.
/// </summary>
/// <param name="Text">What to do.</param>
/// <param name="Minutes">How long it takes.</param>
/// <param name="IsActive">Whether the cook has to attend to it.</param>
public sealed record RecipeStep(
	LocalizedText Text,
	int Minutes,
	bool IsActive);
