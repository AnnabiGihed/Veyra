namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records an approved alarm that did not sound in time, so that the person is told instead of it disappearing.
/// </summary>
/// <param name="StableId">The occurrence.</param>
/// <param name="RingAtUtc">When it should have sounded.</param>
/// <param name="WakeLocal">The local wake time to show.</param>
/// <param name="ZoneId">The zone of that time.</param>
/// <param name="IsNotified">Whether Android showed the notice.</param>
public sealed record MissedAlarm(Guid StableId, DateTimeOffset RingAtUtc, TimeOnly WakeLocal, string ZoneId, bool IsNotified);
