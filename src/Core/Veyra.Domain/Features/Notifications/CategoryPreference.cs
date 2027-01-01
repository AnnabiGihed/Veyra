namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the choices for one kind of reminder.
/// </summary>
/// <param name="Category">The kind.</param>
/// <param name="IsEnabled">Whether its reminders are delivered.</param>
/// <param name="IsGrouped">Whether reminders close together become one notification.</param>
public sealed record CategoryPreference(ReminderCategory Category, bool IsEnabled, bool IsGrouped);
