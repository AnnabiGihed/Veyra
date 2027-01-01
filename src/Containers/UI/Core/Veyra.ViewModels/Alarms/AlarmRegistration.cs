namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is what the phone needs to register one wake alarm and to show it when it rings, without the network.
/// </summary>
/// <param name="RequestCode">The request code of the pending intent.</param>
/// <param name="StableId">The occurrence.</param>
/// <param name="RingAtUtc">The instant to ring.</param>
/// <param name="WakeLocal">The local wake time to show.</param>
/// <param name="ZoneId">The zone of that time.</param>
/// <param name="IsExact">True for AlarmManager.setAlarmClock, false for an inexact notification.</param>
/// <param name="Title">The notification title in the person's language.</param>
/// <param name="Body">The notification text in the person's language.</param>
public sealed record AlarmRegistration(
	int RequestCode,
	Guid StableId,
	DateTimeOffset RingAtUtc,
	TimeOnly WakeLocal,
	string ZoneId,
	bool IsExact,
	string Title,
	string Body)
{
	#region Properties
	/// <summary>
	/// Gets the instant a snoozed alarm rings again, or null; ring at this instant when it is set, otherwise at
	/// <see cref="RingAtUtc"/>, which stays the approved instant.
	/// </summary>
	public DateTimeOffset? SnoozedUntilUtc { get; init; }
	#endregion
}
