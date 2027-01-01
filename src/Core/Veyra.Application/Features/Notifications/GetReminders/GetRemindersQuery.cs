namespace Veyra.Application.Features.Notifications.GetReminders;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the coming reminders.
/// </summary>
/// <param name="Days">The number of days from today.</param>
public sealed record GetRemindersQuery(int Days) : IQuery<ReminderScheduleView>
{
	#region Constants
	/// <summary>
	/// The most days that can be asked at once.
	/// </summary>
	public const int MaximumDays = 14;
	#endregion
}
