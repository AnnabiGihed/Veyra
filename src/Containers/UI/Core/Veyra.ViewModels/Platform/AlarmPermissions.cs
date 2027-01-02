namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says what Android currently lets the app do for alarms and reminders.
/// </summary>
/// <param name="CanScheduleExactAlarms">The result of AlarmManager.canScheduleExactAlarms, true below Android 12.</param>
/// <param name="CanUseFullScreenIntent">The result of NotificationManager.canUseFullScreenIntent, true below Android 14.</param>
/// <param name="CanPostNotifications">Whether notifications are enabled for the app.</param>
public sealed record AlarmPermissions(bool CanScheduleExactAlarms, bool CanUseFullScreenIntent, bool CanPostNotifications)
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether an alarm might make no sound: the alarm volume is zero or total silence is on.
	/// </summary>
	public bool IsSilenced { get; init; }
	#endregion
}
