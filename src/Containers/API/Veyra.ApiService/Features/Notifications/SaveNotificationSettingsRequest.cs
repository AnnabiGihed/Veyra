namespace Veyra.ApiService.Features.Notifications;

using Veyra.ApiService.Features.Shared;
using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the reminder choices to save.
/// </summary>
public sealed record SaveNotificationSettingsRequest
{
	#region Properties
	/// <summary>
	/// Gets the version that was read; 0 before the first save.
	/// </summary>
	[Required]
	[Range(0, int.MaxValue)]
	public required int? ExpectedVersion { get; init; }

	/// <summary>
	/// Gets the start of the quiet hours.
	/// </summary>
	public TimeOnly? QuietFrom { get; init; }

	/// <summary>
	/// Gets the end of the quiet hours.
	/// </summary>
	public TimeOnly? QuietTo { get; init; }

	/// <summary>
	/// Gets the most reminders a day.
	/// </summary>
	[Required]
	[Range(0, NotificationSettingsDetails.MaximumDailyBudget)]
	public required int? DailyBudget { get; init; }

	/// <summary>
	/// Gets the choices per kind; a kind left out has its default.
	/// </summary>
	[Required]
	[NoNullEntries]
	public required IReadOnlyList<CategoryChoiceRequest> Categories { get; init; }
	#endregion
}
