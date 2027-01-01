namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the meal preferences while they are edited. It keeps what the screen does not show, such as cuisines,
///               so that saving does not erase it.
/// </summary>
public sealed class MealPreferencesForm
{
	#region Properties
	/// <summary>
	/// Gets or sets the diets that every proposed meal must fit.
	/// </summary>
	public IEnumerable<DietTag> Diets { get; set; } = [];

	/// <summary>
	/// Gets or sets the allergens that no proposed meal may hold.
	/// </summary>
	public IEnumerable<Allergen> Allergies { get; set; } = [];

	/// <summary>
	/// Gets or sets the ingredients the person does not like.
	/// </summary>
	public IReadOnlyList<Guid> Dislikes { get; set; } = [];

	/// <summary>
	/// Gets or sets the weekly food budget in euro; empty for no limit.
	/// </summary>
	public decimal? WeeklyBudgetEur { get; set; }

	/// <summary>
	/// Gets or sets the most preparation minutes on a working day.
	/// </summary>
	public int WeekdayMinutes { get; set; }

	/// <summary>
	/// Gets or sets the most preparation minutes on Saturday and Sunday.
	/// </summary>
	public int WeekendMinutes { get; set; }

	/// <summary>
	/// Gets or sets the kitchen equipment that is at hand.
	/// </summary>
	public IEnumerable<Equipment> Equipment { get; set; } = [];

	/// <summary>
	/// Gets or sets the people a meal is cooked for.
	/// </summary>
	public int Servings { get; set; } = 1;

	/// <summary>
	/// Gets or sets the meals eaten out, each as <see cref="Slot"/> numbers, which a multiple choice can hold.
	/// </summary>
	public IEnumerable<int> EatingOut { get; set; } = [];
	#endregion

	#region Public Methods
	/// <summary>
	/// Numbers a meal of a weekday.
	/// </summary>
	/// <param name="day">The weekday.</param>
	/// <param name="kind">The meal.</param>
	/// <returns>A number that is different for every day and meal, negative when the meal is unknown.</returns>
	public static int Slot(DayOfWeek day, MealKind kind) => Enum.IsDefined(kind) && Enum.IsDefined(day) ? ((int)day * 10) + (int)kind : -1;

	/// <summary>
	/// Lists the days on which one meal is eaten out.
	/// </summary>
	/// <param name="kind">The meal.</param>
	/// <returns>The weekdays.</returns>
	public IEnumerable<DayOfWeek> DaysOut(MealKind kind) => Enum.GetValues<DayOfWeek>().Where(day => EatingOut.Contains(Slot(day, kind)));

	/// <summary>
	/// Changes the days on which one meal is eaten out; the other meals stay as they are.
	/// </summary>
	/// <param name="kind">The meal.</param>
	/// <param name="days">The weekdays from now on.</param>
	public void EatOut(MealKind kind, IEnumerable<DayOfWeek> days)
	{
		var others = EatingOut.Except(Enum.GetValues<DayOfWeek>().Select(day => Slot(day, kind)));
		EatingOut = others.Concat(days.Select(day => Slot(day, kind))).ToList();
	}

	/// <summary>
	/// Creates the form from the saved preferences.
	/// </summary>
	/// <param name="details">What the server holds.</param>
	/// <returns>The filled form.</returns>
	public static MealPreferencesForm From(MealPreferenceDetails details)
	{
		ArgumentNullException.ThrowIfNull(details);
		return new MealPreferencesForm
		{
			Diets = details.Diets,
			Allergies = details.Allergies,
			Dislikes = details.DislikedIngredientIds,
			WeeklyBudgetEur = details.WeeklyBudgetEur,
			WeekdayMinutes = details.MaxPrepMinutesWeekday,
			WeekendMinutes = details.MaxPrepMinutesWeekend,
			Equipment = details.Equipment,
			Servings = details.Servings,
			EatingOut = details.EatingOut.Select(slot => Slot(slot.Day, slot.Kind)).ToList(),
		};
	}

	/// <summary>
	/// Builds the preferences to save.
	/// </summary>
	/// <param name="saved">The preferences that were read, whose other parts are kept.</param>
	/// <returns>The preferences to send, with everything the form does not show left as saved.</returns>
	public MealPreferenceDetails ToDetails(MealPreferenceDetails saved)
	{
		ArgumentNullException.ThrowIfNull(saved);
		var eatingOut = EatingOut.ToList();
		return saved with
		{
			Diets = Diets.ToList(),
			Allergies = Allergies.ToList(),
			DislikedIngredientIds = Dislikes,
			WeeklyBudgetEur = WeeklyBudgetEur,
			MaxPrepMinutesWeekday = WeekdayMinutes,
			MaxPrepMinutesWeekend = WeekendMinutes,
			Equipment = Equipment.ToList(),
			Servings = Servings,

			// A slot with an unknown meal has no number to rebuild it from, so the saved list is kept and refused as a whole.
			EatingOut = eatingOut.Contains(-1)
				? saved.EatingOut
				: eatingOut.Select(number => new EatingOutSlot((DayOfWeek)(number / 10), (MealKind)(number % 10))).ToList(),
		};
	}
	#endregion
}
