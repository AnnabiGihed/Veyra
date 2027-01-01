namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is what the alarm decisions need from the phone, so that they can be tested without Android.
/// </summary>
public interface IAlarmPlatform
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether an alarm may sound in the foreground now.
	/// </summary>
	bool CanRing { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Arms the alarm: as a wake alarm when it is exact, as an inexact one otherwise.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <param name="atUtc">When it fires.</param>
	/// <returns>True when the phone accepted it.</returns>
	bool Arm(ArmedAlarm alarm, DateTimeOffset atUtc);

	/// <summary>
	/// Arms the inexact backup of a wake alarm, which survives the removal of the exact alarm permission.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <param name="atUtc">When the backup fires.</param>
	/// <returns>True when the phone accepted it.</returns>
	bool ArmBackup(ArmedAlarm alarm, DateTimeOffset atUtc);

	/// <summary>
	/// Cancels the alarm of a request code and its backup.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	void Disarm(int requestCode);

	/// <summary>
	/// Cancels only the backup of a request code.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	void DisarmBackup(int requestCode);

	/// <summary>
	/// Shows an alarm that cannot sound in the foreground as a notification that sounds until the person reacts.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <returns>True when the notification could be posted.</returns>
	bool NotifyFallback(ArmedAlarm alarm);

	/// <summary>
	/// Arms the check that ends a fallback notification nobody reacted to. It belongs to one occurrence, so it never
	/// replaces or cancels the alarm of another.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <param name="atUtc">When to check.</param>
	/// <returns>True when the phone accepted it.</returns>
	bool ArmExpiry(ArmedAlarm alarm, DateTimeOffset atUtc);

	/// <summary>
	/// Removes the notification of one occurrence, and its sound with it.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	void ClearNotification(int requestCode, Guid stableId);

	/// <summary>
	/// Removes the notifications of every occurrence in a range of request codes.
	/// </summary>
	/// <param name="first">The first code, included.</param>
	/// <param name="last">The last code, included.</param>
	void ClearNotifications(int first, int last);

	/// <summary>
	/// Says whether the notification of an occurrence is still on the phone.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>True when it is.</returns>
	bool HasNotification(int requestCode, Guid stableId);

	/// <summary>
	/// Tells the person that an alarm ended without an answer.
	/// </summary>
	/// <param name="alarm">The alarm.</param>
	/// <returns>True when the notice could be shown.</returns>
	bool NotifyMissed(ArmedAlarm alarm);
	#endregion
}
