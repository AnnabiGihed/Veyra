namespace Veyra.ApiService.Features.Catalog;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Catalog.Browse;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves the recipes and ingredients a person may use.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/recipes")]
[Tags("Catalog")]
public sealed class RecipesController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Search recipes.
	/// </summary>
	/// <param name="search">Words of the name.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The most entries.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of the recipes this account may see.</returns>
	[HttpGet]
	[EndpointName("browseRecipes")]
	[EndpointSummary("Search recipes")]
	[ProducesResponseType<PageResult<RecipeSummaryView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	public async Task<IActionResult> BrowseRecipesAsync([FromQuery] string? search, [FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new BrowseRecipesQuery(search, page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read a recipe.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the recipe and its computed nutrition; 404 <c>Catalog.Recipe.NotFound</c>.</returns>
	[HttpGet("{id:guid}")]
	[EndpointName("getRecipe")]
	[EndpointSummary("Read a recipe")]
	[ProducesResponseType<RecipeView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetRecipeAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetRecipeQuery(id), cancellationToken).ConfigureAwait(false));
	#endregion
}
