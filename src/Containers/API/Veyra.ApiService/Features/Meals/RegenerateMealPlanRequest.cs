namespace Veyra.ApiService.Features.Meals;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks to plan the unlocked meals again.
/// </summary>
public sealed record RegenerateMealPlanRequest
{
	#region Properties
	/// <summary>
	/// Gets the seed; another number gives another choice.
	/// </summary>
	public int? Seed { get; init; }

	/// <summary>
	/// Gets the revision that was read.
	/// </summary>
	[Required]
	public required int ExpectedRevision { get; init; }
	#endregion
}
