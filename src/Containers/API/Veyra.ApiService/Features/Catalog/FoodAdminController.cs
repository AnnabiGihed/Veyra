namespace Veyra.ApiService.Features.Catalog;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Authentication;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.ChangeStatus;
using Veyra.Application.Features.Catalog.SaveFood;
using Veyra.Application.Features.Catalog.StaffCatalog;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff maintain the shared foods.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/admin/catalog/foods")]
[Tags("Catalog administration")]
[Authorize(Policy = AuthenticationExtensions.StaffPolicy)]
public sealed class FoodAdminController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List foods for staff.
	/// </summary>
	/// <param name="search">Words of the name.</param>
	/// <param name="status">The status.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The most entries.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of foods in every status.</returns>
	[HttpGet]
	[EndpointName("listFoodRecords")]
	[EndpointSummary("List foods for staff")]
	[ProducesResponseType<PageResult<FoodRecordView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListFoodRecordsAsync([FromQuery] string? search, [FromQuery] CatalogStatus? status, [FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListFoodRecordsQuery(search, status, page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read one food for staff.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the food as staff see it; 404 <c>Catalog.Food.NotFound</c>.</returns>
	[HttpGet("{id:guid}")]
	[EndpointName("getFoodRecord")]
	[EndpointSummary("Read one food for staff")]
	[ProducesResponseType<FoodRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetFoodRecordAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetFoodRecordQuery(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Create a food draft.
	/// </summary>
	/// <param name="request">The details of the new food.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new food; 400 for details the food rules refuse; 409 <c>Catalog.Barcode.Taken</c>.</returns>
	[HttpPost]
	[EndpointName("createFoodRecord")]
	[EndpointSummary("Create a food draft")]
	[ProducesResponseType<FoodRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateFoodRecordAsync(SaveFoodRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveFoodCommand(null, request.Details, null, false), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change the food.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="request">The new details and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed food; 400 for details the food rules refuse; 404 <c>Catalog.Food.NotFound</c>; 409 <c>Catalog.Barcode.Taken</c> or <c>Catalog.Entry.VersionMismatch</c>.</returns>
	[HttpPut("{id:guid}")]
	[EndpointName("updateFoodRecord")]
	[EndpointSummary("Change the food")]
	[ProducesResponseType<FoodRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateFoodRecordAsync(Guid id, SaveFoodRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveFoodCommand(id, request.Details, request.ExpectedVersion, false), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Publish the food.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once published; 400 <c>Catalog.Source.Required</c>; 404 <c>Catalog.Food.NotFound</c>.</returns>
	[HttpPost("{id:guid}/publish")]
	[EndpointName("publishFood")]
	[EndpointSummary("Publish the food")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> PublishFoodAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new ChangeCatalogStatusCommand(CatalogKind.Food, id, true), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Withdraw the food.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once withdrawn; 404 <c>Catalog.Food.NotFound</c>; 409 <c>Catalog.Entry.StatusInvalid</c>.</returns>
	[HttpPost("{id:guid}/withdraw")]
	[EndpointName("withdrawFood")]
	[EndpointSummary("Withdraw the food")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> WithdrawFoodAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new ChangeCatalogStatusCommand(CatalogKind.Food, id, false), cancellationToken).ConfigureAwait(false));
	#endregion
}
