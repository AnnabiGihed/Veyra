namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries meal preferences.
/// </summary>
/// <param name="Details">The preferences.</param>
/// <param name="ExpectedVersion">The version that was read; zero for the first save.</param>
public sealed record SaveMealPreferencesRequest(
	MealPreferenceDetails Details,
	int ExpectedVersion);
