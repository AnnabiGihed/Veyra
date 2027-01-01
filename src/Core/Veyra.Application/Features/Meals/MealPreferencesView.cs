namespace Veyra.Application.Features.Meals;

using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the meal preferences.
/// </summary>
/// <param name="Details">The preferences.</param>
/// <param name="UnavailableIngredientIds">What is temporarily not to be had.</param>
/// <param name="Version">The version to send with a change; zero before the first save.</param>
public sealed record MealPreferencesView(MealPreferenceDetails Details, IReadOnlyList<Guid> UnavailableIngredientIds, int Version)
{
	#region Factory Methods
	/// <summary>
	/// Shows preferences.
	/// </summary>
	/// <param name="preferences">The preferences.</param>
	/// <returns>The view.</returns>
	public static MealPreferencesView From(MealPreferences preferences)
	{
		ArgumentNullException.ThrowIfNull(preferences);
		return new(preferences.Details, preferences.UnavailableIngredientIds, preferences.Version);
	}
	#endregion
}
