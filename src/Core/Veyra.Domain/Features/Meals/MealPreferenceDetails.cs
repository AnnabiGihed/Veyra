namespace Veyra.Domain.Features.Meals;

using System.Text.Json.Serialization;
using Veyra.Domain.Features.Catalog;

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
	DayOfWeek BatchWeekday)
{
	#region Constants
	/// <summary>
	/// The most servings one meal may be planned for.
	/// </summary>
	public const int MaximumServings = 12;

	/// <summary>
	/// The highest repetition limit, once a day.
	/// </summary>
	public const int MaximumRepetition = 7;

	/// <summary>
	/// The most ingredients in one list.
	/// </summary>
	public const int MaximumIngredients = 200;

	/// <summary>
	/// The minutes of one day.
	/// </summary>
	private const int MinutesPerDay = 1440;

	/// <summary>
	/// The time offered before a person chooses.
	/// </summary>
	private const int DefaultWeekdayMinutes = 45;

	/// <summary>
	/// The time offered before a person chooses, for weekends.
	/// </summary>
	private const int DefaultWeekendMinutes = 90;

	/// <summary>
	/// The repetition offered before a person chooses.
	/// </summary>
	private const int DefaultRepetition = 2;
	#endregion

	#region Static Instances
	/// <summary>
	/// Gets the preferences of a person who has not chosen yet.
	/// </summary>
	public static MealPreferenceDetails Default { get; } = new(
		[],
		[],
		[],
		[],
		null,
		DefaultWeekdayMinutes,
		DefaultWeekendMinutes,
		[Catalog.Equipment.Oven, Catalog.Equipment.Hob],
		1,
		[MealKind.Breakfast, MealKind.Lunch, MealKind.Dinner],
		[],
		DefaultRepetition,
		false,
		DayOfWeek.Sunday);
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether every list is present, known and within limits.
	/// </summary>
	[JsonIgnore]
	public bool IsValid => HasKnownFilters && HasKnownHabits && HasValidNumbers;

	/// <summary>
	/// Gets a value indicating whether the filter lists are present and known.
	/// </summary>
	private bool HasKnownFilters =>
		Diets?.All(Enum.IsDefined) == true
		&& Allergies?.All(Enum.IsDefined) == true
		&& DislikedIngredientIds is { Count: <= MaximumIngredients }
		&& Cuisines?.All(Enum.IsDefined) == true
		&& Equipment?.All(Enum.IsDefined) == true;

	/// <summary>
	/// Gets a value indicating whether meals, eating out and batch day are known.
	/// </summary>
	private bool HasKnownHabits =>
		MealKinds is { Count: > 0 }
		&& MealKinds.All(Enum.IsDefined)
		&& EatingOut?.All(slot => slot is not null && Enum.IsDefined(slot.Day) && Enum.IsDefined(slot.Kind)) == true
		&& Enum.IsDefined(BatchWeekday);

	/// <summary>
	/// Gets a value indicating whether the numbers lie within limits.
	/// </summary>
	private bool HasValidNumbers =>
		Servings is > 0 and <= MaximumServings
		&& RepetitionLimit is > 0 and <= MaximumRepetition
		&& MaxPrepMinutesWeekday is >= 0 and <= MinutesPerDay
		&& MaxPrepMinutesWeekend is >= 0 and <= MinutesPerDay
		&& !(WeeklyBudgetEur <= 0);
	#endregion
}
