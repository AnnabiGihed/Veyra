namespace Veyra.ApiService.Features.Meals;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the revision a change starts from.
/// </summary>
public sealed record MealRevisionRequest
{
	#region Properties
	/// <summary>
	/// Gets the revision that was read.
	/// </summary>
	[Required]
	public required int ExpectedRevision { get; init; }
	#endregion
}
