namespace Veyra.ApiService.Features.Notifications;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the choices for one kind of reminder.
/// </summary>
public sealed record CategoryChoiceRequest
{
	#region Properties
	/// <summary>
	/// Gets the kind.
	/// </summary>
	[Required]
	public required ReminderCategory? Category { get; init; }

	/// <summary>
	/// Gets a value indicating whether its reminders are delivered.
	/// </summary>
	[Required]
	public required bool? IsEnabled { get; init; }

	/// <summary>
	/// Gets a value indicating whether reminders close together become one.
	/// </summary>
	[Required]
	public required bool? IsGrouped { get; init; }
	#endregion
}
