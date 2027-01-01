namespace Veyra.ApiService.Features.Pantry;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using System.ComponentModel.DataAnnotations;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Pantry;
using Veyra.Application.Features.Pantry.AdjustItem;
using Veyra.Application.Features.Pantry.DeleteItem;
using Veyra.Application.Features.Pantry.ListItems;
using Veyra.Application.Features.Pantry.SaveItem;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves the pantry.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/pantry")]
[Tags("Pantry")]
public sealed class PantryController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List the pantry.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of pantry items; 403 while the pantry is off.</returns>
	[HttpGet("items")]
	[EndpointName("listPantryItems")]
	[EndpointSummary("List the pantry")]
	[ProducesResponseType<PageResult<PantryItemView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListPantryItemsAsync([FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListPantryItemsQuery(page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Add an item to the pantry.
	/// </summary>
	/// <param name="request">The item to add.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new item; 400 <c>Pantry.Item.IngredientUnknown</c> or <c>Pantry.Item.Invalid</c>; 403 while the pantry is off.</returns>
	[HttpPost("items")]
	[EndpointName("addPantryItem")]
	[EndpointSummary("Add an item to the pantry")]
	[ProducesResponseType<PantryItemView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> AddPantryItemAsync(SavePantryItemRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SavePantryItemCommand(null, new PantryItemDetails(request.IngredientId, request.Name, request.Quantity, request.Unit, request.ExpiresOn, request.Storage), null), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Replace a pantry item.
	/// </summary>
	/// <param name="id">The identifier of the pantry item to replace.</param>
	/// <param name="request">The new details and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed item; 400 <c>Pantry.Item.IngredientUnknown</c> or <c>Pantry.Item.Invalid</c>; 403 while the pantry is off; 404 <c>Pantry.Item.NotFound</c>; 409 <c>Pantry.Item.VersionMismatch</c>.</returns>
	[HttpPut("items/{id:guid}")]
	[EndpointName("updatePantryItem")]
	[EndpointSummary("Replace a pantry item")]
	[ProducesResponseType<PantryItemView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdatePantryItemAsync(Guid id, SavePantryItemRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SavePantryItemCommand(id, new PantryItemDetails(request.IngredientId, request.Name, request.Quantity, request.Unit, request.ExpiresOn, request.Storage), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Delete a pantry item.
	/// </summary>
	/// <param name="id">The identifier of the pantry item to delete.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the item is deleted; 403 while the pantry is off; 404 <c>Pantry.Item.NotFound</c>.</returns>
	[HttpDelete("items/{id:guid}")]
	[EndpointName("deletePantryItem")]
	[EndpointSummary("Delete a pantry item")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeletePantryItemAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeletePantryItemCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Add or remove an amount.
	/// </summary>
	/// <param name="id">The identifier of the pantry item to adjust.</param>
	/// <param name="request">The amount to add or remove and the reason.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the item and its new quantity; 400 <c>Pantry.Item.AdjustmentInvalid</c>; 403 while the pantry is off; 404 <c>Pantry.Item.NotFound</c>; 409 <c>Pantry.Item.NotEnoughStock</c>.</returns>
	[HttpPost("items/{id:guid}/adjustments")]
	[EndpointName("adjustPantryItem")]
	[EndpointSummary("Add or remove an amount")]
	[ProducesResponseType<PantryItemView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> AdjustPantryItemAsync(Guid id, AdjustPantryItemRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new AdjustPantryItemCommand(id, request.Delta, request.Reason), cancellationToken).ConfigureAwait(false));
	#endregion
}
