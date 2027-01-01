namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says where a registered alarm is in its life; persisted, so values are only ever appended.
/// </summary>
public enum AlarmPhase
{
	/// <summary>
	/// Waits for its time.
	/// </summary>
	Scheduled = 0,

	/// <summary>
	/// Was delivered and may still be sounding.
	/// </summary>
	Ringing = 1,

	/// <summary>
	/// Was put off and rings again later.
	/// </summary>
	Snoozed = 2,

	/// <summary>
	/// Is being removed; kept until Android confirmed it so that a stop cannot leave it behind.
	/// </summary>
	Cancelling = 3,
}
