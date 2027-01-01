namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gathers one day of every module that is on. A section of a module that is off is null.
/// </summary>
/// <param name="Date">The day in the home time zone.</param>
/// <param name="NextReminder">The first reminder still to come, or <see langword="null"/>.</param>
/// <param name="Sleep">Null when sleep planning is off or has nothing for the day.</param>
/// <param name="Routines">Null when routines are off.</param>
/// <param name="Meals">Null when meal planning is off.</param>
/// <param name="Hydration">Null when water tracking is off.</param>
/// <param name="Food">Null when food tracking is off.</param>
/// <param name="Activity">Null when activity is off.</param>
/// <param name="Supplements">Null when supplements are off.</param>
/// <param name="Shopping">Null when shopping is off.</param>
public sealed record TodayView(
	DateOnly Date,
	ScheduledReminder? NextReminder,
	TodaySleep? Sleep,
	TodayRoutines? Routines,
	TodayMeals? Meals,
	TodayHydration? Hydration,
	TodayFood? Food,
	TodayActivity? Activity,
	TodaySupplements? Supplements,
	TodayShopping? Shopping);
