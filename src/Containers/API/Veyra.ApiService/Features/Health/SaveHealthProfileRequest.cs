namespace Veyra.ApiService.Features.Health;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the declared health details.
/// </summary>
public sealed record SaveHealthProfileRequest
{
	#region Properties
	/// <summary>
	/// Gets the date of birth.
	/// </summary>
	[Required]
	public required DateOnly BirthDate { get; init; }

	/// <summary>
	/// Gets the formula reference.
	/// </summary>
	[Required]
	public required FormulaReference FormulaReference { get; init; }

	/// <summary>
	/// Gets the height.
	/// </summary>
	[Required]
	public required int HeightCm { get; init; }

	/// <summary>
	/// Gets the activity level.
	/// </summary>
	[Required]
	public required ActivityLevel ActivityLevel { get; init; }

	/// <summary>
	/// Gets the waist.
	/// </summary>
	public int? WaistCm { get; init; }

	/// <summary>
	/// Gets the declared conditions; empty when none.
	/// </summary>
	[Required]
	public required IReadOnlyList<HealthConcern> Concerns { get; init; }

	/// <summary>
	/// Gets the version that was read; zero for the first save.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the domain details.
	/// </summary>
	/// <returns>The details.</returns>
	public HealthProfileDetails ToDetails() => new(
		BirthDate,
		FormulaReference,
		HeightCm,
		ActivityLevel,
		WaistCm,
		Concerns.Aggregate(HealthConcern.None, (all, concern) => all | concern));
	#endregion
}
