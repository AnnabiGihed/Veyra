namespace Veyra.Application.Features.Meals;

using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Combines the preferences of a person and the professional guidance in force into the rules no ingredient may
///               break.
/// </summary>
public static class PersonalDietaryRules
{
	#region Public Methods
	/// <summary>
	/// Builds the rules.
	/// </summary>
	/// <param name="own">The meal preferences.</param>
	/// <param name="records">The professional guidance of the person; only what is applied counts.</param>
	/// <returns>The rules.</returns>
	public static DietaryRules From(MealPreferences own, IReadOnlyList<ProfessionalGuidance> records)
	{
		ArgumentNullException.ThrowIfNull(own);
		ArgumentNullException.ThrowIfNull(records);
		return new DietaryRules(
			own.Details.Allergies,
			own.Details.Diets,
			own.Details.DislikedIngredientIds,
			own.UnavailableIngredientIds,
			GuidanceExclusions.From(records.Select(record => record.InForce).OfType<GuidanceRevision>().SelectMany(revision => revision.AvoidIngredientTags)));
	}
	#endregion
}
