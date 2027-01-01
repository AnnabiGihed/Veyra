namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a reason why the registered alarms may not be enough.
/// </summary>
public enum AlarmWarning
{
	/// <summary>
	/// The fourteen days covered by the last synchronization end within three days.
	/// </summary>
	WindowEnding = 0,

	/// <summary>
	/// The schedule was not fetched for two days.
	/// </summary>
	SnapshotStale = 1,

	/// <summary>
	/// The alarm cannot open over the lock screen.
	/// </summary>
	NoFullScreen = 2,

	/// <summary>
	/// An approved alarm did not sound.
	/// </summary>
	AlarmMissed = 3,

	/// <summary>
	/// The stored alarms were damaged and must be restored by a synchronization.
	/// </summary>
	RestoreRequired = 4,

	/// <summary>
	/// The server sent something this version cannot read; the app must be updated.
	/// </summary>
	UpdateRequired = 5,

	/// <summary>
	/// The alarm volume is zero or total silence is on, so an alarm would not be heard.
	/// </summary>
	SoundOff = 6,

	/// <summary>
	/// Android does not allow exact alarms, so alarms are only late notifications.
	/// </summary>
	ExactAlarmsOff = 7,
}
