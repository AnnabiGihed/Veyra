namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes one reminder, before the choices of the person are applied. It carries codes and names the person
///               entered, never prepared text.
/// </summary>
/// <param name="Category">The kind.</param>
/// <param name="AtUtc">The instant.</param>
/// <param name="SubjectId">What the reminder is about.</param>
/// <param name="DurationMinutes">The duration of what it is about, or zero.</param>
/// <param name="Code">The code the phone turns into text.</param>
/// <param name="Name">The name of the subject, or null without one.</param>
/// <param name="IsSettled">Whether it needs no reminder any more, because it is done or recorded. A settled proposal keeps its
/// place in the grouping, the water cap and the daily budget, and is left out only of the answer.</param>
public sealed record ReminderCandidate(ReminderCategory Category, DateTimeOffset AtUtc, Guid SubjectId, int DurationMinutes, string Code, string? Name, bool IsSettled = false);
