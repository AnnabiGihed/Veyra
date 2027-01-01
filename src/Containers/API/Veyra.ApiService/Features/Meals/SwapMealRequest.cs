namespace Veyra.ApiService.Features.Meals;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Swaps the recipe of a meal.
/// </summary>
public sealed record SwapMealRequest
{
	#region Properties
	/// <summary>
	/// Gets the recipe to cook.
	/// </summary>
	[Required]
	public required Guid RecipeId { get; init; }

	/// <summary>
	/// Gets the revision that was read.
	/// </summary>
	[Required]
	public required int ExpectedRevision { get; init; }
	#endregion
}
