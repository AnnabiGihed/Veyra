namespace Veyra.Application.Features.Notifications.GetReminders;

using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the phone the reminders to register locally.
/// </summary>
/// <param name="From">The first local date.</param>
/// <param name="To">The last local date.</param>
/// <param name="Reminders">The notifications to come.</param>
/// <param name="Dropped">The proposals left out, with the reason.</param>
public sealed record ReminderScheduleView(DateOnly From, DateOnly To, IReadOnlyList<ScheduledReminder> Reminders, IReadOnlyList<DroppedReminder> Dropped);
