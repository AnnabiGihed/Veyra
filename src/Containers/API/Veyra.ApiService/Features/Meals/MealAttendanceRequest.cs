namespace Veyra.ApiService.Features.Meals;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says whether a meal is cooked.
/// </summary>
public sealed record MealAttendanceRequest
{
	#region Properties
	/// <summary>
	/// Gets what happens at the meal.
	/// </summary>
	[Required]
	public required MealAttendance State { get; init; }

	/// <summary>
	/// Gets the revision that was read.
	/// </summary>
	[Required]
	public required int ExpectedRevision { get; init; }
	#endregion
}
