namespace Veyra.ApiService.Features.Supplements;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a supplement or medicine as entered.
/// </summary>
public sealed record SupplementRequest
{
	#region Properties
	/// <summary>
	/// Gets the name.
	/// </summary>
	[Required]
	public required string Name { get; init; }

	/// <summary>
	/// Gets whether it is a supplement or a medicine.
	/// </summary>
	[Required]
	public required SupplementKind Kind { get; init; }

	/// <summary>
	/// Gets who proposed it.
	/// </summary>
	[Required]
	public required SupplementOrigin Origin { get; init; }

	/// <summary>
	/// Gets the dose as entered.
	/// </summary>
	public string? DoseText { get; init; }

	/// <summary>
	/// Gets the days.
	/// </summary>
	[Required]
	public required IReadOnlyList<DayOfWeek> Weekdays { get; init; }

	/// <summary>
	/// Gets the times.
	/// </summary>
	[Required]
	public required IReadOnlyList<TimeOnly> Times { get; init; }

	/// <summary>
	/// Gets a value indicating whether reminders are on.
	/// </summary>
	[Required]
	public required bool RemindersEnabled { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the domain details.
	/// </summary>
	/// <returns>The details.</returns>
	public SupplementDetails ToDetails() => new(
		Name,
		Kind,
		Origin,
		DoseText ?? string.Empty,
		Weekdays.ToWeekdays(),
		Times,
		RemindersEnabled);
	#endregion
}
