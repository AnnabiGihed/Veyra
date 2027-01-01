namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes one notification for the phone to register.
/// </summary>
/// <param name="Id">Stays the same as long as the kind, the first subject and the instant do.</param>
/// <param name="Category">The kind.</param>
/// <param name="AtUtc">The instant.</param>
/// <param name="Items">What it is about; more than one when grouped.</param>
public sealed record ScheduledReminder(
	Guid Id,
	ReminderCategory Category,
	DateTimeOffset AtUtc,
	IReadOnlyList<ReminderItem> Items);
