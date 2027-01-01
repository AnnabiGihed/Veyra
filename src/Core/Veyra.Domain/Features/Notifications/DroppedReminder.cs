namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one proposed reminder that is not delivered.
/// </summary>
/// <param name="Category">The kind.</param>
/// <param name="SubjectId">What it was about.</param>
/// <param name="AtUtc">The instant.</param>
/// <param name="Reason">Why.</param>
public sealed record DroppedReminder(ReminderCategory Category, Guid SubjectId, DateTimeOffset AtUtc, DropReason Reason);
