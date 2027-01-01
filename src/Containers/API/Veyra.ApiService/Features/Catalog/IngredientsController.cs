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
/// Purpose     : Serves the published ingredients, for own recipes and dislikes.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/ingredients")]
[Tags("Catalog")]
public sealed class IngredientsController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Search ingredients.
	/// </summary>
	/// <param name="search">Words of the name.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The most entries.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of published ingredients that match.</returns>
	[HttpGet]
	[EndpointName("searchIngredients")]
	[EndpointSummary("Search ingredients")]
	[ProducesResponseType<PageResult<IngredientSummaryView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	public async Task<IActionResult> SearchIngredientsAsync([FromQuery] string? search, [FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SearchIngredientsQuery(search, page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read ingredients by identifier.
	/// </summary>
	/// <param name="id">The identifiers, at most 100; unknown and unpublished ones are left out.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the ingredients found for the identifiers.</returns>
	[HttpGet("by-id")]
	[EndpointName("listIngredientsById")]
	[EndpointSummary("Read ingredients by identifier")]
	[ProducesResponseType<IReadOnlyList<IngredientSummaryView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	public async Task<IActionResult> ListIngredientsByIdAsync([FromQuery, Required, Length(1, ListIngredientsByIdQuery.MaximumIds)] Guid[] id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListIngredientsByIdQuery(id), cancellationToken).ConfigureAwait(false));
	#endregion
}
