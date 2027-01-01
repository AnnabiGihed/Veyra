namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is everything the phone needs to ring one alarm and to arm it again, without the app's data, the network or
///               a signed-in session.
/// </summary>
/// <param name="RequestCode">The request code the coordinator gave.</param>
/// <param name="StableId">The occurrence.</param>
/// <param name="RingAtUtc">The approved instant.</param>
/// <param name="WakeLocal">The local wake time to show.</param>
/// <param name="ZoneId">The zone of that time.</param>
/// <param name="IsExact">Whether it rings as a wake alarm or is only a notification.</param>
/// <param name="Title">The title in the person's language.</param>
/// <param name="Body">The text in the person's language.</param>
/// <param name="Snoozes">How often it was postponed.</param>
/// <param name="SnoozedUntilUtc">When a postponed alarm rings again, or null.</param>
/// <param name="SoundedForUtc">The instant that really sounded or was shown, so that no later delivery rings it again.</param>
/// <param name="NotifiedAtUtc">When it was shown as a notification that still waits for the person, or null.</param>
public sealed record ArmedAlarm(
	int RequestCode,
	Guid StableId,
	DateTimeOffset RingAtUtc,
	TimeOnly WakeLocal,
	string ZoneId,
	bool IsExact,
	string Title,
	string Body,
	int Snoozes = 0,
	DateTimeOffset? SnoozedUntilUtc = null,
	DateTimeOffset? SoundedForUtc = null,
	DateTimeOffset? NotifiedAtUtc = null)
{
	#region Properties
	/// <summary>
	/// Gets the instant at which it rings next.
	/// </summary>
	public DateTimeOffset NextRingUtc => SnoozedUntilUtc ?? RingAtUtc;
	#endregion
}
