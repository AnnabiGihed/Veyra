namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names one thing a notification is about.
/// </summary>
/// <param name="SubjectId">The thing.</param>
/// <param name="Code">The code the phone turns into text.</param>
/// <param name="Name">Its name, or null without one.</param>
/// <param name="DurationMinutes">Its duration, or zero.</param>
public sealed record ReminderItem(Guid SubjectId, string Code, string? Name, int DurationMinutes);
