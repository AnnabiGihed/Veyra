namespace Veyra.ApiService.Features.Hydration;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Hydration;
using Veyra.Application.Features.Hydration.AddWater;
using Veyra.Application.Features.Hydration.DeleteWater;
using Veyra.Application.Features.Hydration.GetHydrationDay;
using Veyra.Application.Features.Hydration.GetHydrationSettings;
using Veyra.Application.Features.Hydration.GetHydrationWeek;
using Veyra.Application.Features.Hydration.SaveHydrationSettings;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves water tracking.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/hydration")]
[Tags("Hydration")]
public sealed class HydrationController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Read the water settings.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the hydration settings; 403 while hydration is off.</returns>
	[HttpGet("settings")]
	[EndpointName("getHydrationSettings")]
	[EndpointSummary("Read the water settings")]
	[ProducesResponseType<HydrationSettingsView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetHydrationSettingsAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetHydrationSettingsQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Save the water settings.
	/// </summary>
	/// <param name="request">The target, serving size and drinking hours, with the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the saved settings; 400 <c>Hydration.Settings.Invalid</c> or for values that break the input rules; 403 while hydration is off; 409 <c>Hydration.Settings.VersionMismatch</c>, or <c>Health.Policy.NotApproved</c> when you set your own target.</returns>
	[HttpPut("settings")]
	[EndpointName("saveHydrationSettings")]
	[EndpointSummary("Save the water settings")]
	[ProducesResponseType<HydrationSettingsView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveHydrationSettingsAsync(SaveHydrationSettingsRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveHydrationSettingsCommand(request.ToDetails(), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Log a drink.
	/// </summary>
	/// <param name="request">The amount in millilitres and when it was drunk.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the logged drink; 400 for an amount or time the rules refuse, or an operation identifier that is missing or too old; 403 while hydration is off; 409 for a reused operation identifier.</returns>
	[HttpPost("entries")]
	[EndpointName("addWater")]
	[EndpointSummary("Log a drink")]
	[ProducesResponseType<AddedWater>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> AddWaterAsync(AddWaterRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new AddWaterCommand(new WaterDrink(request.ConsumedAtUtc, request.AmountMl, request.Source), request.OperationId, request.RecordedAtUtc), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Undo a drink.
	/// </summary>
	/// <param name="id">The logged drink.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the drink is deleted; 403 while hydration is off; 404 <c>Hydration.Entry.NotFound</c>.</returns>
	[HttpDelete("entries/{id:guid}")]
	[EndpointName("deleteWater")]
	[EndpointSummary("Undo a drink")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteWaterAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteWaterCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the water of a day.
	/// </summary>
	/// <param name="date">The local date to show.</param>
	/// <param name="isHot">Whether the person says the day is hot.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the drinks, target and pace of the date; 403 while hydration is off.</returns>
	[HttpGet("days/{date}")]
	[EndpointName("getHydrationDay")]
	[EndpointSummary("Read the water of a day")]
	[ProducesResponseType<HydrationDayView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> GetHydrationDayAsync(DateOnly date, [FromQuery] bool isHot, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetHydrationDayQuery(date, isHot), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the water of a week.
	/// </summary>
	/// <param name="monday">The first day of the week to show.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the totals of the week; 400 for values that break the input rules; 403 while hydration is off.</returns>
	[HttpGet("weeks/{monday}")]
	[EndpointName("getHydrationWeek")]
	[EndpointSummary("Read the water of a week")]
	[ProducesResponseType<IReadOnlyList<WaterDayTotal>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetHydrationWeekAsync(DateOnly monday, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetHydrationWeekQuery(monday), cancellationToken).ConfigureAwait(false));
	#endregion
}
