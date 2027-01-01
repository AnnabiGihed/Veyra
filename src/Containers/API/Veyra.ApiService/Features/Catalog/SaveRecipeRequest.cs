namespace Veyra.ApiService.Features.Catalog;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a recipe.
/// </summary>
public sealed record SaveRecipeRequest
{
	#region Properties
	/// <summary>
	/// Gets the recipe.
	/// </summary>
	[Required]
	public required RecipeContent Content { get; init; }

	/// <summary>
	/// Gets the version that was read, for a change.
	/// </summary>
	public int? ExpectedVersion { get; init; }
	#endregion
}
