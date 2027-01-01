namespace Veyra.ApiService.Features.Meals;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists what is not to be had.
/// </summary>
public sealed record UnavailableIngredientsRequest
{
	#region Properties
	/// <summary>
	/// Gets the ingredients; an empty list clears it.
	/// </summary>
	[Required]
	public required IReadOnlyList<Guid> IngredientIds { get; init; }
	#endregion
}
