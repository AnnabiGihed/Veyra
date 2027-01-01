namespace Veyra.Application.Features.Notifications;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the days and the account for which reminders are proposed.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="First">The first local date.</param>
/// <param name="Last">The last local date.</param>
/// <param name="Zone">The home zone.</param>
/// <param name="Now">The current instant.</param>
public sealed record ReminderWindow(AccountId AccountId, DateOnly First, DateOnly Last, TimeZoneInfo Zone, DateTimeOffset Now)
{
	#region Properties
	/// <summary>
	/// Gets the local date of now.
	/// </summary>
	public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(Now, Zone).DateTime);
	#endregion

	#region Public Methods
	/// <summary>
	/// Lists the dates of the window.
	/// </summary>
	/// <returns>The dates in order.</returns>
	public IEnumerable<DateOnly> Dates() => Enumerable.Range(0, Last.DayNumber - First.DayNumber + 1).Select(First.AddDays);

	/// <summary>
	/// Turns a local date and time into an instant, as ADR-0018 decides for clock changes.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="time">The local time.</param>
	/// <returns>The instant.</returns>
	public DateTimeOffset At(DateOnly date, TimeOnly time) => At(date.ToDateTime(time));

	/// <summary>
	/// Turns a local date and time into an instant, as ADR-0018 decides for clock changes.
	/// </summary>
	/// <param name="local">The local date and time.</param>
	/// <returns>The instant.</returns>
	public DateTimeOffset At(DateTime local) => Veyra.Domain.Features.Scheduling.LocalTimeResolver.Resolve(local, Zone).AtUtc;
	#endregion
}
