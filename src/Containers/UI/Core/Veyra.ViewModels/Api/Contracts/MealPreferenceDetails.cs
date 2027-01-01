namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what a person wants from a week of meals.
/// </summary>
/// <param name="Diets">The diets every ingredient must suit.</param>
/// <param name="Allergies">Allergens that are never planned.</param>
/// <param name="DislikedIngredientIds">Ingredients to leave out.</param>
/// <param name="Cuisines">Preferred cooking traditions.</param>
/// <param name="WeeklyBudgetEur">The most to spend on a week.</param>
/// <param name="MaxPrepMinutesWeekday">Time at the stove on a working day.</param>
/// <param name="MaxPrepMinutesWeekend">Time at the stove on Saturday and Sunday.</param>
/// <param name="Equipment">What the kitchen has.</param>
/// <param name="Servings">How many portions each meal needs.</param>
/// <param name="MealKinds">The meals to plan each day.</param>
/// <param name="EatingOut">Weekly meals eaten elsewhere.</param>
/// <param name="RepetitionLimit">The most times one recipe appears in a week.</param>
/// <param name="BatchCooking">Whether to cook ahead and reuse leftovers.</param>
/// <param name="BatchWeekday">The day of the batch session.</param>
public sealed record MealPreferenceDetails(
	IReadOnlyList<DietTag> Diets,
	IReadOnlyList<Allergen> Allergies,
	IReadOnlyList<Guid> DislikedIngredientIds,
	IReadOnlyList<Cuisine> Cuisines,
	decimal? WeeklyBudgetEur,
	int MaxPrepMinutesWeekday,
	int MaxPrepMinutesWeekend,
	IReadOnlyList<Equipment> Equipment,
	int Servings,
	IReadOnlyList<MealKind> MealKinds,
	IReadOnlyList<EatingOutSlot> EatingOut,
	int RepetitionLimit,
	bool BatchCooking,
	DayOfWeek BatchWeekday);
