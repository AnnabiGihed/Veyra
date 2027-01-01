namespace Veyra.Web.Features.Catalog;

using Microsoft.AspNetCore.Components;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the nutrition that the API computed for the published content of a recipe.
/// </summary>
public partial class PublishedNutrition
{
	#region Parameters
	/// <summary>
	/// Gets or sets the computed values, or nothing.
	/// </summary>
	[Parameter]
	public PublishedRecipeView? Recipe { get; set; }
	#endregion

	#region Private Helpers
	/// <summary>
	/// Writes a computed value with at most two decimals.
	/// </summary>
	/// <param name="value">The value.</param>
	/// <returns>The text in Belgian notation.</returns>
	private static string Short(decimal value) => BelgianText.Format(Math.Round(value, 2));
	#endregion
}
