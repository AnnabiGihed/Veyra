namespace Veyra.ApiService.Features.FoodTracking;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.FoodTracking;
using Veyra.Application.Features.FoodTracking.CopyDay;
using Veyra.Application.Features.FoodTracking.Day;
using Veyra.Application.Features.FoodTracking.DeleteEntry;
using Veyra.Application.Features.FoodTracking.LogFood;
using Veyra.Application.Features.FoodTracking.Recent;
using Veyra.Application.Features.FoodTracking.Search;
using Veyra.Application.Features.FoodTracking.UpdateEntry;
using Veyra.Application.Features.FoodTracking.Week;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves food logging and its summaries.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/tracking")]
[Tags("Food tracking")]
public sealed class FoodTrackingController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Search foods and recipes.
	/// </summary>
	/// <param name="term">At least two characters.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The most entries.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of foods that match; 403 while food tracking is off.</returns>
	[HttpGet("foods/search")]
	[EndpointName("searchFoods")]
	[EndpointSummary("Search foods and recipes")]
	[ProducesResponseType<FoodSearchView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> SearchFoodsAsync([FromQuery, Required, MinLength(2)] string term, [FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SearchFoodsQuery(term, page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Look a barcode up.
	/// </summary>
	/// <param name="barcode">The EAN code.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the food carrying the barcode; 403 while food tracking is off; 404 <c>Catalog.Food.NotFound</c>.</returns>
	[HttpGet("foods/barcodes/{barcode}")]
	[EndpointName("getFoodByBarcode")]
	[EndpointSummary("Look a barcode up")]
	[ProducesResponseType<FoodItemView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetFoodByBarcodeAsync(string barcode, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetFoodByBarcodeQuery(barcode), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Log something eaten.
	/// </summary>
	/// <param name="request">What was eaten and how much, with the operation identifier that makes a repeat safe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the logged entry; 400 <c>Tracking.Entry.Invalid</c>, <c>Tracking.Entry.UnitInvalid</c>, <c>Tracking.Entry.InFuture</c> or an operation identifier that is missing or too old; 403 while the needed feature is off; 404 when the food, recipe, planned meal or replayed entry is not found; 409 for a reused operation identifier.</returns>
	[HttpPost("entries")]
	[EndpointName("logFood")]
	[EndpointSummary("Log something eaten")]
	[ProducesResponseType<FoodEntryView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> LogFoodAsync(LogFoodRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new LogFoodCommand(new LoggedFood(request.Source, request.ReferenceId, request.Quantity, request.Unit, request.Meal, request.ConsumedAtUtc, request.Kcal, request.Protein, request.Name), request.OperationId, request.RecordedAtUtc), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change the amount of an entry.
	/// </summary>
	/// <param name="id">The entry.</param>
	/// <param name="request">The new quantity and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed entry; 400 for a quantity the entry rules refuse; 403 while food tracking is off; 404 <c>Tracking.Entry.NotFound</c>; 409 <c>Tracking.Entry.VersionMismatch</c>.</returns>
	[HttpPut("entries/{id:guid}")]
	[EndpointName("updateFoodEntry")]
	[EndpointSummary("Change the amount of an entry")]
	[ProducesResponseType<FoodEntryView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateFoodEntryAsync(Guid id, UpdateFoodEntryRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new UpdateFoodEntryCommand(id, request.Quantity, request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Delete an entry.
	/// </summary>
	/// <param name="id">The entry.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the entry is deleted; 403 while food tracking is off; 404 <c>Tracking.Entry.NotFound</c>.</returns>
	[HttpDelete("entries/{id:guid}")]
	[EndpointName("deleteFoodEntry")]
	[EndpointSummary("Delete an entry")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteFoodEntryAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteFoodEntryCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List recently logged foods.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the foods logged recently; 403 while food tracking is off.</returns>
	[HttpGet("recent")]
	[EndpointName("getRecentFoods")]
	[EndpointSummary("List recently logged foods")]
	[ProducesResponseType<IReadOnlyList<FoodEntryView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetRecentFoodsAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetRecentFoodsQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read a day of eating.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the entries and totals of the date; 403 while food tracking is off.</returns>
	[HttpGet("days/{date}")]
	[EndpointName("getFoodDay")]
	[EndpointSummary("Read a day of eating")]
	[ProducesResponseType<DaySummaryView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetFoodDayAsync(DateOnly date, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetFoodDayQuery(date), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Copy another day onto a day.
	/// </summary>
	/// <param name="date">The day to copy onto.</param>
	/// <param name="request">What to copy, with the operation identifier that makes a repeat safe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the result of the copy; 400 <c>Tracking.Entry.InFuture</c> or an operation identifier that is missing or too old; 403 while food tracking is off; 404 <c>Tracking.Copy.Empty</c> when there is nothing to copy; 409 for a reused operation identifier.</returns>
	[HttpPost("days/{date}/copies")]
	[EndpointName("copyFoodDay")]
	[EndpointSummary("Copy another day onto a day")]
	[ProducesResponseType<CopiedDayView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CopyFoodDayAsync(DateOnly date, CopyFoodDayRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CopyFoodDayCommand(new DayCopy(date, request.From, request.Meal), request.OperationId, request.RecordedAtUtc), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read a week of eating.
	/// </summary>
	/// <param name="monday">The Monday of the week.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the totals of the week; 400 <c>Meals.Plan.NotAMonday</c>; 403 while food tracking is off.</returns>
	[HttpGet("weeks/{monday}")]
	[EndpointName("getFoodWeek")]
	[EndpointSummary("Read a week of eating")]
	[ProducesResponseType<FoodWeekView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetFoodWeekAsync(DateOnly monday, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetFoodWeekQuery(monday), cancellationToken).ConfigureAwait(false));
	#endregion
}
