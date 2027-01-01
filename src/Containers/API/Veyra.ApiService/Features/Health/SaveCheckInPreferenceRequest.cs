namespace Veyra.ApiService.Features.Health;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the check-in preference.
/// </summary>
public sealed record SaveCheckInPreferenceRequest
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether reminders are on.
	/// </summary>
	[Required]
	public required bool IsEnabled { get; init; }

	/// <summary>
	/// Gets the months between them.
	/// </summary>
	[Required]
	public required int IntervalMonths { get; init; }

	/// <summary>
	/// Gets the topics.
	/// </summary>
	[Required]
	public required IReadOnlyList<CheckInTopic> Topics { get; init; }
	#endregion
}
