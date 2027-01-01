namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one alarm the phone registered or intends to register, with what is needed to ring it without the
///               schedule.
/// </summary>
/// <param name="StableId">The server's identifier of the occurrence.</param>
/// <param name="RequestCode">The Android request code, unique among registered alarms.</param>
/// <param name="RingAtUtc">The approved instant.</param>
/// <param name="Delivery">How Android last accepted it; Missing while it did not.</param>
public sealed record RegisteredAlarm(Guid StableId, int RequestCode, DateTimeOffset RingAtUtc, AlarmDeliveryStatus Delivery)
{
	#region Properties
	/// <summary>
	/// Gets the local wake time to show.
	/// </summary>
	public TimeOnly WakeLocal { get; init; }

	/// <summary>
	/// Gets the zone of the wake time.
	/// </summary>
	public string ZoneId { get; init; } = string.Empty;

	/// <summary>
	/// Gets where the alarm is in its life.
	/// </summary>
	public AlarmPhase Phase { get; init; }

	/// <summary>
	/// Gets the instant a snoozed alarm rings again, or null when it was never snoozed.
	/// </summary>
	public DateTimeOffset? SnoozedUntilUtc { get; init; }

	/// <summary>
	/// Gets the latest instant the alarm was meant to sound, which is the end of its last snooze.
	/// </summary>
	public DateTimeOffset DueAtUtc => SnoozedUntilUtc ?? RingAtUtc;
	#endregion
}
