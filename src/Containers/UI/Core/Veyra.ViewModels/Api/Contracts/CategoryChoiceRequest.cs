namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the choices for one kind of reminder.
/// </summary>
/// <param name="Category">The kind of reminder switched on or off.</param>
/// <param name="IsEnabled">Whether its reminders are delivered.</param>
/// <param name="IsGrouped">Whether reminders close together become one.</param>
public sealed record CategoryChoiceRequest(
	ReminderCategory? Category,
	bool? IsEnabled,
	bool? IsGrouped);
