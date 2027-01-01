namespace Veyra.ApiService.Features.Scheduling;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Scheduling;
using Veyra.Application.Features.Scheduling.DeleteDayOverride;
using Veyra.Application.Features.Scheduling.ListDayOverrides;
using Veyra.Application.Features.Scheduling.ListHolidays;
using Veyra.Application.Features.Scheduling.SaveDayOverride;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Manages date overrides and lists the legal holidays.
/// </summary>
/// <param name="sender">Sends requests to their handlers.</param>
[Route("api/v{version:apiVersion}/schedule")]
[Tags("Schedule")]
public sealed class CalendarController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Lists the overrides of at most 92 dates.
	/// </summary>
	/// <param name="from">The first date.</param>
	/// <param name="to">The last date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the day overrides of the period; 400 for values that break the input rules; 403 while sleep planning is off.</returns>
	[HttpGet("overrides")]
	[EndpointName("listDayOverrides")]
	[EndpointSummary("List date overrides")]
	[ProducesResponseType<IReadOnlyList<DayOverrideView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListOverridesAsync([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListDayOverridesQuery(from, to), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Sets what differs on a date.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="request">What differs.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the saved override; 400 <c>Schedule.Override.Invalid</c> or <c>Schedule.Override.DateOutOfRange</c>; 403 while sleep planning is off.</returns>
	[HttpPut("overrides/{date}")]
	[EndpointName("saveDayOverride")]
	[EndpointSummary("Override a date")]
	[ProducesResponseType<DayOverrideView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveOverrideAsync(DateOnly date, DayOverrideRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveDayOverrideCommand(date, new DayChange(request.Kind, request.StartTime, request.ExtraCommuteMinutes ?? 0)), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Returns a date to the usual week.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the override is deleted; 403 while sleep planning is off; 404 <c>Schedule.Override.NotFound</c>.</returns>
	[HttpDelete("overrides/{date}")]
	[EndpointName("deleteDayOverride")]
	[EndpointSummary("Remove a date override")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteOverrideAsync(DateOnly date, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteDayOverrideCommand(date), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Lists the Belgian legal holidays of a year from 2020 to 2100.
	/// </summary>
	/// <param name="year">The year.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the public holidays of the year; 400 for values that break the input rules; 403 while sleep planning is off.</returns>
	[HttpGet("holidays")]
	[EndpointName("listHolidays")]
	[EndpointSummary("List legal holidays")]
	[ProducesResponseType<IReadOnlyList<PublicHoliday>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListHolidaysAsync([FromQuery] int year, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListHolidaysQuery(year), cancellationToken).ConfigureAwait(false));
	#endregion
}
