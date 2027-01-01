namespace Veyra.ViewModels.Demo;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the fictional day, routine, meals and shopping list of the demo; it contains nothing about a real
///               person.
/// </summary>
/// <param name="localizer">Words the fictional names.</param>
/// <param name="clock">Keeps the fictional content on today's date.</param>
public sealed class DemoData(ILocalizer localizer, TimeProvider clock)
{
	#region Static Instances
	/// <summary>
	/// A recognisable identifier space that no real record uses.
	/// </summary>
	private static readonly Guid[] Ids = Enumerable.Range(1, 12).Select(number => new Guid(number, 0, 0, new byte[8])).ToArray();
	#endregion

	#region Properties
	/// <summary>
	/// Gets the today.
	/// </summary>
	private DateOnly Today => DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
	#endregion

	#region Public Methods
	/// <summary>
	/// Finds the fictional answer of a type.
	/// </summary>
	/// <param name="type">The answer type.</param>
	/// <returns>The answer, or null when the demo has none.</returns>
	public object? Find(Type type)
	{
		ArgumentNullException.ThrowIfNull(type);
		if (type == typeof(TodayView))
		{
			return Day();
		}

		if (type == typeof(MealPlanView))
		{
			return Meals();
		}

		return type == typeof(ShoppingListView) ? Shopping() : null;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Ats.
	/// </summary>
	/// <param name="hour">Hour of the day, 0 to 23.</param>
	/// <param name="minute">Minute of the hour.</param>
	/// <returns>That time today, in UTC, which the demo uses as its zone.</returns>
	private DateTimeOffset At(int hour, int minute) => new(Today.ToDateTime(new TimeOnly(hour, minute)), TimeSpan.Zero);

	/// <summary>
	/// Builds the fictional overview of today.
	/// </summary>
	/// <returns>A made-up day with a reminder, sleep, routines, meals, water and shopping.</returns>
	private TodayView Day()
	{
		var alarm = new AlarmView(Ids[0], Today, new TimeOnly(6, 30), "UTC", At(6, 30), ClockChange.None);
		return new TodayView(
			Today,
			new ScheduledReminder(Ids[1], ReminderCategory.Water, At(10, 0), []),
			new TodaySleep(alarm, null),
			new TodayRoutines([Task(2, "Demo.Task.Stretch", At(6, 40)), Task(3, "Demo.Task.Lunchbox", At(7, 5))], null),
			new TodayMeals(Slots().Take(3).ToList(), null),
			new TodayHydration(new HydrationDayView(Today, new HydrationTarget(2000, true, null, null), 750, 1250, [], []), null),
			null,
			null,
			null,
			new TodayShopping(Ids[4], 3, new TripSlot(Today.AddDays(1), new TimeOnly(18, 0)), null));
	}

	/// <summary>
	/// Builds a fictional routine task.
	/// </summary>
	/// <param name="id">A small number from which a fixed identifier is made.</param>
	/// <param name="key">The text key of the routine's name, translated by the localizer.</param>
	/// <param name="at">When the routine is planned.</param>
	/// <returns>A routine of the demo day, still to be done.</returns>
	private OccurrenceView Task(int id, string key, DateTimeOffset at) =>
		new(Ids[id], Today, Ids[id], localizer[key], at, 15, DayPart.Morning, true, null);

	/// <summary>
	/// Slotses.
	/// </summary>
	/// <returns>The fictional meals of the demo week.</returns>
	private List<MealSlotView> Slots() =>
	[
		Slot(5, MealKind.Breakfast, "Demo.Meal.Porridge"),
		Slot(6, MealKind.Lunch, "Demo.Meal.Soup"),
		Slot(7, MealKind.Dinner, "Demo.Meal.Stew"),
	];

	/// <summary>
	/// Builds one fictional planned meal.
	/// </summary>
	/// <param name="id">A small number from which a fixed identifier is made.</param>
	/// <param name="kind">Breakfast, lunch, dinner or snack.</param>
	/// <param name="key">The text key of the recipe name.</param>
	/// <returns>A planned meal with a made-up recipe.</returns>
	private MealSlotView Slot(int id, MealKind kind, string key) =>
		new(Ids[id], Today, kind, SlotState.Planned, null, 1, localizer[key], 1, 1, false, null, null, [], [], [], null, null, false, null);

	/// <summary>
	/// Mealses.
	/// </summary>
	/// <returns>The fictional meal plan of this week.</returns>
	private MealPlanView Meals() => new(
		Ids[8], Today.AddDays(-(((int)Today.DayOfWeek + 6) % 7)), 1, 1, MealPlanStatus.Active, "demo", false, Slots(), [], null, null);

	/// <summary>
	/// Shoppings.
	/// </summary>
	/// <returns>The fictional shopping list of this week.</returns>
	private ShoppingListView Shopping() => new(
		Ids[4],
		Today,
		Today.AddDays(6),
		1,
		1,
		ShoppingListStatus.Open,
		null,
		[Line(9, "Demo.Item.Oats", 500, QuantityUnit.Gram, Aisle.Pantry), Line(10, "Demo.Item.Carrots", 1, QuantityUnit.Kilogram, Aisle.Produce), Line(11, "Demo.Item.Milk", 1, QuantityUnit.Litre, Aisle.Dairy)]);

	/// <summary>
	/// Builds one fictional shopping line.
	/// </summary>
	/// <param name="id">A small number from which a fixed identifier is made.</param>
	/// <param name="key">The text key of the item name.</param>
	/// <param name="amount">How much to buy, in <paramref name="unit"/>.</param>
	/// <param name="unit">What the amount is counted in.</param>
	/// <param name="aisle">The shop section of the item.</param>
	/// <returns>A line of the demo shopping list, not yet ticked.</returns>
	private ShoppingLineView Line(int id, string key, decimal amount, QuantityUnit unit, Aisle aisle) =>
		new(Ids[id], true, null, localizer[key], amount, 0, amount, unit, null, null, null, null, aisle, [], false, null);
	#endregion
}
