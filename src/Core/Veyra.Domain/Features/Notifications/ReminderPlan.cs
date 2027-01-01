namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds what is delivered and what is not.
/// </summary>
/// <param name="Reminders">The notifications in time order.</param>
/// <param name="Dropped">The proposals left out, in time order.</param>
public sealed record ReminderPlan(IReadOnlyList<ScheduledReminder> Reminders, IReadOnlyList<DroppedReminder> Dropped);
