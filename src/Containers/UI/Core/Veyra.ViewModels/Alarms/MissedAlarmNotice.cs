namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the notification that tells the person an alarm did not sound.
/// </summary>
/// <param name="StableId">The occurrence.</param>
/// <param name="RingAtUtc">When it should have sounded.</param>
/// <param name="Title">The title in the person's language.</param>
/// <param name="Body">The text in the person's language.</param>
public sealed record MissedAlarmNotice(Guid StableId, DateTimeOffset RingAtUtc, string Title, string Body);
