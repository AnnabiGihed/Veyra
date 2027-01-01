namespace Veyra.Application.Features.Today;

using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gathers one day of every module that is on. A section of a module that is off is null.
/// </summary>
/// <param name="Date">The date.</param>
public sealed record TodayView(DateOnly Date)
{
	#region Properties
	/// <summary>
	/// Gets the next notification of the date, or null.
	/// </summary>
	public ScheduledReminder? NextReminder { get; init; }

	/// <summary>
	/// Gets the sleep section.
	/// </summary>
	public TodaySleep? Sleep { get; init; }

	/// <summary>
	/// Gets the routine section.
	/// </summary>
	public TodayRoutines? Routines { get; init; }

	/// <summary>
	/// Gets the meal section.
	/// </summary>
	public TodayMeals? Meals { get; init; }

	/// <summary>
	/// Gets the water section.
	/// </summary>
	public TodayHydration? Hydration { get; init; }

	/// <summary>
	/// Gets the food section.
	/// </summary>
	public TodayFood? Food { get; init; }

	/// <summary>
	/// Gets the activity section.
	/// </summary>
	public TodayActivity? Activity { get; init; }

	/// <summary>
	/// Gets the supplement section.
	/// </summary>
	public TodaySupplements? Supplements { get; init; }

	/// <summary>
	/// Gets the shopping section.
	/// </summary>
	public TodayShopping? Shopping { get; init; }
	#endregion
}
