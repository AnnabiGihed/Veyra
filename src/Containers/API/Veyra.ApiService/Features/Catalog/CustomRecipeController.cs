namespace Veyra.ApiService.Features.Catalog;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.DeleteCustom;
using Veyra.Application.Features.Catalog.ListOwn;
using Veyra.Application.Features.Catalog.SaveRecipe;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves the own recipes of a person.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/me/custom-recipes")]
[Tags("Catalog")]
public sealed class CustomRecipeController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Lists the recipes the person created.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the request.</param>
	/// <returns>One page.</returns>
	[HttpGet]
	[EndpointName("listCustomRecipes")]
	[EndpointSummary("List own recipes")]
	[ProducesResponseType<PageResult<RecipeRecordView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListCustomRecipesAsync(
		[FromQuery, PageNumber] int? page,
		[FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize,
		CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListOwnRecipesQuery(page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Create an own recipe.
	/// </summary>
	/// <param name="request">The content of the new own recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new own recipe; 400 <c>Catalog.Recipe.Invalid</c>, also for an ingredient that is not published; 403 while food tracking is off.</returns>
	[HttpPost]
	[EndpointName("createCustomRecipe")]
	[EndpointSummary("Create an own recipe")]
	[ProducesResponseType<RecipeRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateCustomRecipeAsync(SaveRecipeRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveRecipeCommand(null, request.Content, null, true), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change an own recipe.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="request">The new content and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed own recipe; 400 <c>Catalog.Recipe.Invalid</c>, also for an ingredient that is not published; 403 while food tracking is off; 404 <c>Catalog.Recipe.NotFound</c>; 409 <c>Catalog.Entry.VersionMismatch</c>.</returns>
	[HttpPut("{id:guid}")]
	[EndpointName("updateCustomRecipe")]
	[EndpointSummary("Change an own recipe")]
	[ProducesResponseType<RecipeRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateCustomRecipeAsync(Guid id, SaveRecipeRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveRecipeCommand(id, request.Content, request.ExpectedVersion, true), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Delete an own recipe.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the own recipe is deleted; 403 while food tracking is off; 404 <c>Catalog.Recipe.NotFound</c>.</returns>
	[HttpDelete("{id:guid}")]
	[EndpointName("deleteCustomRecipe")]
	[EndpointSummary("Delete an own recipe")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteCustomRecipeAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteCustomEntryCommand(CatalogKind.Recipe, id), cancellationToken).ConfigureAwait(false));
	#endregion
}
