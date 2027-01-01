namespace Veyra.ViewModels.Reminders;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is one reminder to register, or to cancel when it carries no details.
/// </summary>
/// <param name="Entry">The registry entry concerned.</param>
/// <param name="Details">The reminder to register, or null.</param>
public sealed record ReminderOperation(RegisteredReminder Entry, ScheduledReminder? Details);
