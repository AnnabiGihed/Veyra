namespace Veyra.ApiService.Features.Catalog;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Authentication;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.ChangeStatus;
using Veyra.Application.Features.Catalog.SaveIngredient;
using Veyra.Application.Features.Catalog.StaffCatalog;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff maintain the shared ingredients.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/admin/catalog/ingredients")]
[Tags("Catalog administration")]
[Authorize(Policy = AuthenticationExtensions.StaffPolicy)]
public sealed class IngredientAdminController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List ingredients for staff.
	/// </summary>
	/// <param name="search">Words of the name.</param>
	/// <param name="status">The status.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The most entries.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of ingredients in every status.</returns>
	[HttpGet]
	[EndpointName("listIngredientRecords")]
	[EndpointSummary("List ingredients for staff")]
	[ProducesResponseType<PageResult<IngredientRecordView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListIngredientRecordsAsync([FromQuery] string? search, [FromQuery] CatalogStatus? status, [FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListIngredientRecordsQuery(search, status, page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read one ingredient for staff.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the ingredient as staff see it; 404 <c>Catalog.Ingredient.NotFound</c>.</returns>
	[HttpGet("{id:guid}")]
	[EndpointName("getIngredientRecord")]
	[EndpointSummary("Read one ingredient for staff")]
	[ProducesResponseType<IngredientRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetIngredientRecordAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetIngredientRecordQuery(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Create an ingredient draft.
	/// </summary>
	/// <param name="request">The details of the new ingredient.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new ingredient; 400 <c>Catalog.Ingredient.Invalid</c>.</returns>
	[HttpPost]
	[EndpointName("createIngredientRecord")]
	[EndpointSummary("Create an ingredient draft")]
	[ProducesResponseType<IngredientRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateIngredientRecordAsync(SaveIngredientRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveIngredientCommand(null, request.Details, null), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change the ingredient.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <param name="request">The new details and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed ingredient; 400 <c>Catalog.Ingredient.Invalid</c> or <c>Catalog.Source.Required</c>; 404 <c>Catalog.Ingredient.NotFound</c>; 409 <c>Catalog.Entry.VersionMismatch</c> or <c>Catalog.Ingredient.InUse</c>.</returns>
	[HttpPut("{id:guid}")]
	[EndpointName("updateIngredientRecord")]
	[EndpointSummary("Change the ingredient")]
	[ProducesResponseType<IngredientRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateIngredientRecordAsync(Guid id, SaveIngredientRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveIngredientCommand(id, request.Details, request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Publish the ingredient.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once published; 400 <c>Catalog.Source.Required</c>; 404 <c>Catalog.Ingredient.NotFound</c>.</returns>
	[HttpPost("{id:guid}/publish")]
	[EndpointName("publishIngredient")]
	[EndpointSummary("Publish the ingredient")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> PublishIngredientAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new ChangeCatalogStatusCommand(CatalogKind.Ingredient, id, true), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Withdraw the ingredient.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once withdrawn; 404 <c>Catalog.Ingredient.NotFound</c>; 409 <c>Catalog.Entry.StatusInvalid</c>.</returns>
	[HttpPost("{id:guid}/withdraw")]
	[EndpointName("withdrawIngredient")]
	[EndpointSummary("Withdraw the ingredient")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> WithdrawIngredientAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new ChangeCatalogStatusCommand(CatalogKind.Ingredient, id, false), cancellationToken).ConfigureAwait(false));
	#endregion
}
