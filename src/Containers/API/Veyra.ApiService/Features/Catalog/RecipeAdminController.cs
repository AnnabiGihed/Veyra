namespace Veyra.ApiService.Features.Catalog;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Authentication;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.ChangeStatus;
using Veyra.Application.Features.Catalog.SaveRecipe;
using Veyra.Application.Features.Catalog.StaffCatalog;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff maintain the shared recipes.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/admin/catalog/recipes")]
[Tags("Catalog administration")]
[Authorize(Policy = AuthenticationExtensions.StaffPolicy)]
public sealed class RecipeAdminController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List recipes for staff.
	/// </summary>
	/// <param name="search">Words of the name.</param>
	/// <param name="status">The status.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The most entries.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of recipes in every status.</returns>
	[HttpGet]
	[EndpointName("listRecipeRecords")]
	[EndpointSummary("List recipes for staff")]
	[ProducesResponseType<PageResult<RecipeRecordView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListRecipeRecordsAsync([FromQuery] string? search, [FromQuery] CatalogStatus? status, [FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListRecipeRecordsQuery(search, status, page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read one recipe for staff.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the recipe as staff see it; 404 <c>Catalog.Recipe.NotFound</c>.</returns>
	[HttpGet("{id:guid}")]
	[EndpointName("getRecipeRecord")]
	[EndpointSummary("Read one recipe for staff")]
	[ProducesResponseType<RecipeRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetRecipeRecordAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetRecipeRecordQuery(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Create a recipe draft.
	/// </summary>
	/// <param name="request">The content of the new recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new recipe; 400 <c>Catalog.Recipe.Invalid</c>.</returns>
	[HttpPost]
	[EndpointName("createRecipeRecord")]
	[EndpointSummary("Create a recipe draft")]
	[ProducesResponseType<RecipeRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateRecipeRecordAsync(SaveRecipeRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveRecipeCommand(null, request.Content, null, false), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change the recipe.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="request">The new content and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed recipe; 400 <c>Catalog.Recipe.Invalid</c>; 404 <c>Catalog.Recipe.NotFound</c>; 409 <c>Catalog.Entry.VersionMismatch</c>, also <c>Catalog.Recipe.IngredientUnpublished</c> for a published recipe.</returns>
	[HttpPut("{id:guid}")]
	[EndpointName("updateRecipeRecord")]
	[EndpointSummary("Change the recipe")]
	[ProducesResponseType<RecipeRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateRecipeRecordAsync(Guid id, SaveRecipeRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveRecipeCommand(id, request.Content, request.ExpectedVersion, false), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Publish the recipe.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once published; 404 <c>Catalog.Recipe.NotFound</c>; 409 <c>Catalog.Recipe.IngredientUnpublished</c>.</returns>
	[HttpPost("{id:guid}/publish")]
	[EndpointName("publishRecipe")]
	[EndpointSummary("Publish the recipe")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> PublishRecipeAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new ChangeCatalogStatusCommand(CatalogKind.Recipe, id, true), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Withdraw the recipe.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once withdrawn; 404 <c>Catalog.Recipe.NotFound</c>; 409 <c>Catalog.Entry.StatusInvalid</c>.</returns>
	[HttpPost("{id:guid}/withdraw")]
	[EndpointName("withdrawRecipe")]
	[EndpointSummary("Withdraw the recipe")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> WithdrawRecipeAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new ChangeCatalogStatusCommand(CatalogKind.Recipe, id, false), cancellationToken).ConfigureAwait(false));
	#endregion
}
