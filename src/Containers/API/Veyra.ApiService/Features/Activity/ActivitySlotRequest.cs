namespace Veyra.ApiService.Features.Activity;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a weekly slot.
/// </summary>
public sealed record ActivitySlotRequest
{
	#region Properties
	/// <summary>
	/// Gets the weekday.
	/// </summary>
	[Required]
	public required DayOfWeek Weekday { get; init; }

	/// <summary>
	/// Gets what the slot is tied to.
	/// </summary>
	[Required]
	public required ActivityAnchor Anchor { get; init; }

	/// <summary>
	/// Gets the time.
	/// </summary>
	public TimeOnly? Time { get; init; }

	/// <summary>
	/// Gets the kind.
	/// </summary>
	[Required]
	public required ActivityKind Kind { get; init; }

	/// <summary>
	/// Gets the duration.
	/// </summary>
	[Required]
	public required int Minutes { get; init; }

	/// <summary>
	/// Gets a value indicating whether it happens outside.
	/// </summary>
	[Required]
	public required bool IsOutdoor { get; init; }

	/// <summary>
	/// Gets the indoor alternative.
	/// </summary>
	public ActivityKind? IndoorAlternative { get; init; }

	/// <summary>
	/// Gets the preparation time.
	/// </summary>
	public int? PreparationMinutes { get; init; }

	/// <summary>
	/// Gets the travel time.
	/// </summary>
	public int? TravelMinutes { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the domain slot.
	/// </summary>
	/// <returns>The slot.</returns>
	public ActivitySlot ToSlot() => new(
		Weekday,
		Anchor,
		Time,
		Kind,
		Minutes,
		IsOutdoor,
		IndoorAlternative,
		PreparationMinutes ?? 0,
		TravelMinutes ?? 0);
	#endregion
}
