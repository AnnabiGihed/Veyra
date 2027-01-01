namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the meal preferences.
/// </summary>
/// <param name="Details">The preferences.</param>
/// <param name="UnavailableIngredientIds">What is temporarily not to be had.</param>
/// <param name="Version">The version to send with a change; zero before the first save.</param>
public sealed record MealPreferencesView(
	MealPreferenceDetails Details,
	IReadOnlyList<Guid> UnavailableIngredientIds,
	int Version);
