namespace Veyra.ApiService.Features.Shopping;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Shopping;
using Veyra.Application.Features.Shopping.Comparison;
using Veyra.Application.Features.Shopping.Complete;
using Veyra.Application.Features.Shopping.CreateList;
using Veyra.Application.Features.Shopping.GetList;
using Veyra.Application.Features.Shopping.Lines;
using Veyra.Application.Features.Shopping.Preferences;
using Veyra.Application.Features.Shopping.Regenerate;
using Veyra.Application.Features.Shopping.Skip;
using Veyra.Application.Features.Shopping.Trip;
using Veyra.Domain.Features.Retail;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves shopping choices, lists and trips.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/shopping")]
[Tags("Shopping")]
public sealed class ShoppingController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Read the shopping choices.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the choices, the defaults before the first save; 403 while shopping is off.</returns>
	[HttpGet("preferences")]
	[EndpointName("getShoppingPreferences")]
	[EndpointSummary("Read the shopping choices")]
	[ProducesResponseType<ShoppingPreferencesView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetShoppingPreferencesAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetShoppingPreferencesQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Save the shopping choices.
	/// </summary>
	/// <param name="request">The choices and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the saved choices; 400 <c>Shopping.Preferences.Invalid</c>; 403 while shopping is off; 409
	/// <c>Shopping.Preferences.VersionMismatch</c>.
	/// </returns>
	[HttpPut("preferences")]
	[EndpointName("saveShoppingPreferences")]
	[EndpointSummary("Save the shopping choices")]
	[ProducesResponseType<ShoppingPreferencesView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveShoppingPreferencesAsync(SaveShoppingPreferencesRequest request, CancellationToken cancellationToken)
	{
		var details = new ShoppingPreferenceDetails(
			ShoppingDay: request.ShoppingDay,
			ShoppingTime: request.ShoppingTime,
			StoreIds: request.StoreIds,
			Channel: request.Channel,
			IsEveningSummaryOn: request.IsEveningSummaryOn,
			EveningSummaryTime: request.EveningSummaryTime,
			IsLocationReminderOn: request.IsLocationReminderOn);
		return HandleResult(await Sender.Send(new SaveShoppingPreferencesCommand(details, request.ExpectedVersion), cancellationToken).ConfigureAwait(false));
	}

	/// <summary>
	/// Make a shopping list.
	/// </summary>
	/// <param name="request">The first and last day the list covers.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the list; 400 <c>Shopping.List.WindowInvalid</c>; 403 while shopping is off; 409
	/// <c>Shopping.List.AlreadyOpen</c>.
	/// </returns>
	[HttpPost("lists")]
	[EndpointName("createShoppingList")]
	[EndpointSummary("Make a shopping list")]
	[ProducesResponseType<ShoppingListView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateShoppingListAsync(CreateShoppingListRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CreateShoppingListCommand(request.From, request.To), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the open shopping list.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the list; 403 while shopping is off; 404 <c>Shopping.List.NotFound</c> when none is open.</returns>
	[HttpGet("lists/current")]
	[EndpointName("getCurrentShoppingList")]
	[EndpointSummary("Read the open shopping list")]
	[ProducesResponseType<ShoppingListView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetCurrentShoppingListAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetCurrentShoppingListQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Compute a list again.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="request">The version of the list that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the computed list; 400 when the request cannot be read; 403 while shopping is off; 404
	/// <c>Shopping.List.NotFound</c>; 409 <c>Shopping.List.Closed</c>, <c>Shopping.List.VersionMismatch</c> or
	/// <c>Shopping.List.WindowOver</c>.
	/// </returns>
	[HttpPost("lists/{id:guid}/regeneration")]
	[EndpointName("regenerateShoppingList")]
	[EndpointSummary("Compute a list again")]
	[ProducesResponseType<ShoppingListView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> RegenerateShoppingListAsync(Guid id, ShoppingVersionRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new RegenerateShoppingListCommand(id, request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Add a line.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="request">The ingredient or the name, with the amount, unit and aisle.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the list; 400 <c>Shopping.Line.Invalid</c>; 403 while shopping is off; 404
	/// <c>Shopping.List.NotFound</c>; 409 <c>Shopping.List.Closed</c>.
	/// </returns>
	[HttpPost("lists/{id:guid}/lines")]
	[EndpointName("addShoppingLine")]
	[EndpointSummary("Add a line")]
	[ProducesResponseType<ShoppingListView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> AddShoppingLineAsync(Guid id, AddShoppingLineRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new AddShoppingLineCommand(id, request.IngredientId, request.Name, request.Quantity, request.Unit, request.Aisle), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Remove a line.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="stableId">The line, by the identifier it keeps when the list is computed again.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 204; 403 while shopping is off; 404 <c>Shopping.List.NotFound</c> or <c>Shopping.Line.NotFound</c>; 409
	/// <c>Shopping.List.Closed</c> or <c>Shopping.Line.Checked</c>.
	/// </returns>
	[HttpDelete("lists/{id:guid}/lines/{stableId:guid}")]
	[EndpointName("removeShoppingLine")]
	[EndpointSummary("Remove a line")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> RemoveShoppingLineAsync(Guid id, Guid stableId, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new RemoveShoppingLineCommand(id, stableId), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Check a line off.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="stableId">The line, by the identifier it keeps when the list is computed again.</param>
	/// <param name="request">
	/// Whether the item is in the basket, what the person saw and paid, and the operation identifier that makes a repeated
	/// submission apply once.
	/// </param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the list; 400 <c>Shopping.Line.Invalid</c> or <c>Shopping.List.AmountInvalid</c>; 403 while shopping is
	/// off; 404 <c>Shopping.List.NotFound</c> or <c>Shopping.Line.NotFound</c>; 409 <c>Shopping.List.Closed</c> or
	/// <c>Shopping.Line.Changed</c>.
	/// </returns>
	[HttpPost("lists/{id:guid}/lines/{stableId:guid}/check")]
	[EndpointName("checkShoppingLine")]
	[EndpointSummary("Check a line off")]
	[ProducesResponseType<ShoppingListView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CheckShoppingLineAsync(Guid id, Guid stableId, CheckShoppingLineRequest request, CancellationToken cancellationToken)
	{
		var check = new LineCheck(
			ListId: id,
			StableId: stableId,
			IsChecked: request.IsChecked,
			ActualPriceEur: request.ActualPriceEur,
			Quantity: request.Quantity,
			Packs: request.Packs,
			IngredientId: request.IngredientId,
			ProductId: request.ProductId);
		return HandleResult(await Sender.Send(new CheckShoppingLineCommand(check, request.OperationId, request.RecordedAtUtc), cancellationToken).ConfigureAwait(false));
	}

	/// <summary>
	/// Change the amount or product of a line.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="stableId">The line, by the identifier it keeps when the list is computed again.</param>
	/// <param name="request">The new amount in the unit of the line, or product, and the version of the list that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the list; 400 <c>Shopping.Line.Invalid</c> or <c>Shopping.Line.ProductNotSuitable</c>; 403 while shopping
	/// is off; 404 <c>Shopping.List.NotFound</c> or <c>Shopping.Line.NotFound</c>; 409 <c>Shopping.List.Closed</c>,
	/// <c>Shopping.List.VersionMismatch</c> or <c>Shopping.Line.Checked</c>.
	/// </returns>
	[HttpPut("lists/{id:guid}/lines/{stableId:guid}")]
	[EndpointName("editShoppingLine")]
	[EndpointSummary("Change the amount or product of a line")]
	[ProducesResponseType<ShoppingListView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> EditShoppingLineAsync(Guid id, Guid stableId, EditShoppingLineRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new EditShoppingLineCommand(id, stableId, request.Quantity, request.ProductId, request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Replace a line with a substitute.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="stableId">The line, by the identifier it keeps when the list is computed again.</param>
	/// <param name="request">The substitute ingredient and the version of the list that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the list; 400 <c>Shopping.Line.SubstituteNotOffered</c> or <c>Shopping.Line.SubstituteNotAllowed</c>; 403
	/// while shopping is off; 404 <c>Shopping.List.NotFound</c> or <c>Shopping.Line.NotFound</c>; 409
	/// <c>Shopping.List.Closed</c>, <c>Shopping.List.VersionMismatch</c> or <c>Shopping.Line.Checked</c>.
	/// </returns>
	[HttpPost("lists/{id:guid}/lines/{stableId:guid}/replacement")]
	[EndpointName("replaceShoppingLine")]
	[EndpointSummary("Replace a line with a substitute")]
	[ProducesResponseType<ShoppingListView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ReplaceShoppingLineAsync(Guid id, Guid stableId, ReplaceShoppingLineRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ReplaceShoppingLineCommand(id, stableId, request.IngredientId, request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Compare the basket between preferred stores.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="channel">Whose prices to compare; the saved choice when none is given.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the comparison; 400 when the request cannot be read; 403 while shopping is off; 404 <c>Shopping.List.NotFound</c>.
	/// </returns>
	[HttpGet("lists/{id:guid}/comparison")]
	[EndpointName("compareBasket")]
	[EndpointSummary("Compare the basket between preferred stores")]
	[ProducesResponseType<BasketComparison>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> CompareBasketAsync(Guid id, [FromQuery] SalesChannel? channel, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CompareBasketQuery(id, channel), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Complete a trip.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="request">The version that was read, the total paid in euros and whether to fill the pantry.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the closed list; 400 <c>Shopping.List.AmountInvalid</c>; 403 while shopping is off; 404
	/// <c>Shopping.List.NotFound</c>; 409 <c>Shopping.List.Closed</c> or <c>Shopping.List.VersionMismatch</c>.
	/// </returns>
	[HttpPost("lists/{id:guid}/completion")]
	[EndpointName("completeShoppingTrip")]
	[EndpointSummary("Complete a trip")]
	[ProducesResponseType<ShoppingListView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CompleteShoppingTripAsync(Guid id, CompleteShoppingTripRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CompleteShoppingTripCommand(id, request.ExpectedVersion, request.ActualTotalEur, request.AddToPantry), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Skip a trip.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="request">The version of the list that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// 200 with the skipped list and meals proposed from the pantry; 400 when the request cannot be read; 403 while shopping is off;
	/// 404 <c>Shopping.List.NotFound</c>; 409 <c>Shopping.List.Closed</c> or <c>Shopping.List.VersionMismatch</c>.
	/// </returns>
	[HttpPost("lists/{id:guid}/skip")]
	[EndpointName("skipShoppingTrip")]
	[EndpointSummary("Skip a trip")]
	[ProducesResponseType<SkippedTripView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SkipShoppingTripAsync(Guid id, ShoppingVersionRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SkipShoppingTripCommand(id, request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Suggest when to shop.
	/// </summary>
	/// <param name="id">The shopping list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the suggested trip; 403 while shopping is off; 404 <c>Shopping.List.NotFound</c>.</returns>
	[HttpGet("lists/{id:guid}/trip")]
	[EndpointName("suggestShoppingTrip")]
	[EndpointSummary("Suggest when to shop")]
	[ProducesResponseType<TripSuggestion>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> SuggestShoppingTripAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SuggestTripQuery(id), cancellationToken).ConfigureAwait(false));
	#endregion
}
