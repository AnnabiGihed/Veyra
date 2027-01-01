namespace Veyra.ApiService.Features.Catalog;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using System.ComponentModel.DataAnnotations;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.DeleteCustom;
using Veyra.Application.Features.Catalog.ListOwn;
using Veyra.Application.Features.Catalog.Lookup;
using Veyra.Application.Features.Catalog.SaveFood;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves the own foods of a person.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/me/custom-foods")]
[Tags("Catalog")]
public sealed class CustomFoodController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Lists the foods the person created.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the request.</param>
	/// <returns>One page.</returns>
	[HttpGet]
	[EndpointName("listCustomFoods")]
	[EndpointSummary("List own foods")]
	[ProducesResponseType<PageResult<FoodRecordView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListCustomFoodsAsync(
		[FromQuery, PageNumber] int? page,
		[FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize,
		CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListOwnFoodsQuery(page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Prefill an own food from a barcode.
	/// </summary>
	/// <param name="barcode">The barcode.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the values found for the barcode; 400 <c>Catalog.Barcode.Invalid</c>; 403 while food tracking is off; 404 <c>Catalog.Lookup.NotFound</c>; 409 <c>Catalog.Lookup.Unavailable</c> when the food database cannot be reached.</returns>
	[HttpGet("prefill")]
	[EndpointName("prefillCustomFood")]
	[EndpointSummary("Prefill an own food from a barcode")]
	[ProducesResponseType<FoodDetails>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> PrefillCustomFoodAsync([FromQuery, Required] string barcode, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new PrefillFoodQuery(barcode), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Create an own food.
	/// </summary>
	/// <param name="request">The details of the new own food.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new own food; 400 for details the food rules refuse; 403 while food tracking is off; 409 <c>Catalog.Barcode.Taken</c>.</returns>
	[HttpPost]
	[EndpointName("createCustomFood")]
	[EndpointSummary("Create an own food")]
	[ProducesResponseType<FoodRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateCustomFoodAsync(SaveFoodRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveFoodCommand(null, request.Details, null, true), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change an own food.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="request">The new details and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed own food; 400 for details the food rules refuse; 403 while food tracking is off; 404 <c>Catalog.Food.NotFound</c>; 409 <c>Catalog.Barcode.Taken</c> or <c>Catalog.Entry.VersionMismatch</c>.</returns>
	[HttpPut("{id:guid}")]
	[EndpointName("updateCustomFood")]
	[EndpointSummary("Change an own food")]
	[ProducesResponseType<FoodRecordView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateCustomFoodAsync(Guid id, SaveFoodRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveFoodCommand(id, request.Details, request.ExpectedVersion, true), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Delete an own food.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the own food is deleted; 403 while food tracking is off; 404 <c>Catalog.Food.NotFound</c>.</returns>
	[HttpDelete("{id:guid}")]
	[EndpointName("deleteCustomFood")]
	[EndpointSummary("Delete an own food")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteCustomFoodAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteCustomEntryCommand(CatalogKind.Food, id), cancellationToken).ConfigureAwait(false));
	#endregion
}
