namespace Veyra.ApiService.Features.Sleep;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Sleep;
using Veyra.Application.Features.Sleep.DeleteSleepLog;
using Veyra.Application.Features.Sleep.GetSleepProfile;
using Veyra.Application.Features.Sleep.GetSleepWeek;
using Veyra.Application.Features.Sleep.ListSleepLogs;
using Veyra.Application.Features.Sleep.LogSleep;
using Veyra.Application.Features.Sleep.RecommendSleepNeed;
using Veyra.Application.Features.Sleep.SaveSleepProfile;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Manages the sleep profile and the logged nights.
/// </summary>
/// <param name="sender">Sends requests to their handlers.</param>
[Route("api/v{version:apiVersion}/sleep")]
[Tags("Sleep")]
public sealed class SleepController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Reads the sleep profile.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the sleep profile; 403 while sleep planning is off; 404 <c>Sleep.Profile.NotFound</c>.</returns>
	[HttpGet("profile")]
	[EndpointName("getSleepProfile")]
	[EndpointSummary("Read the sleep profile")]
	[ProducesResponseType<SleepProfileView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetProfileAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetSleepProfileQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Saves the sleep profile. A stale version answers 409.
	/// </summary>
	/// <param name="request">The profile.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the saved profile; 400 <c>Sleep.Profile.DaysInvalid</c>, <c>Sleep.Profile.WorkHoursInvalid</c> or <c>Sleep.Profile.OutOfRange</c>; 403 while sleep planning is off; 409 <c>Sleep.Profile.VersionMismatch</c>.</returns>
	[HttpPut("profile")]
	[EndpointName("saveSleepProfile")]
	[EndpointSummary("Save the sleep profile")]
	[ProducesResponseType<SleepProfileView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveProfileAsync(SaveSleepProfileRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveSleepProfileCommand(request.ToSettings(), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Recommends a sleep need from the age and the nights logged in the last four weeks. It is a POST because an age does not
	/// belong in an address; nothing is stored.
	/// </summary>
	/// <param name="request">The age group, when no health profile tells the age.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the recommendation, or with the reason why there is none; 400 for an unknown age group; 403 while sleep planning is off.</returns>
	[HttpPost("recommendation")]
	[EndpointName("recommendSleepNeed")]
	[EndpointSummary("Recommend a sleep need")]
	[ProducesResponseType<SleepAdvice>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> RecommendNeedAsync(RecommendSleepNeedRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new RecommendSleepNeedQuery(request.AgeGroup), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Lists the nights of at most 92 wake dates.
	/// </summary>
	/// <param name="from">The first wake date.</param>
	/// <param name="to">The last wake date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the nights logged in the period; 400 for values that break the input rules; 403 while sleep planning is off.</returns>
	[HttpGet("logs")]
	[EndpointName("listSleepLogs")]
	[EndpointSummary("List logged nights")]
	[ProducesResponseType<IReadOnlyList<SleepLogView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListLogsAsync([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListSleepLogsQuery(from, to), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Records a night. A Health Connect record needs that feature; importing it again changes nothing.
	/// </summary>
	/// <param name="request">The night.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the logged night; 400 for a duration, quality or source the rules refuse, or an operation identifier that is missing or too old; 403 while sleep planning or Health Connect is off; 404 <c>Sleep.Log.NotFound</c>; 409 <c>Sleep.Log.DateTaken</c>, <c>HealthConnect.Record.Deleted</c> or a reused operation identifier.</returns>
	[HttpPost("logs")]
	[EndpointName("logSleep")]
	[EndpointSummary("Log a night")]
	[ProducesResponseType<SleepLogView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> LogAsync(LogSleepRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new LogSleepCommand(new SleptNight(request.BedAtUtc, request.WokeAtUtc, request.Source, request.SourceId, request.Quality), request.OperationId, request.RecordedAtUtc), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Deletes a logged night.
	/// </summary>
	/// <param name="id">The night.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the night is deleted; 403 while sleep planning is off; 404 <c>Sleep.Log.NotFound</c>.</returns>
	[HttpDelete("logs/{id:guid}")]
	[EndpointName("deleteSleepLog")]
	[EndpointSummary("Delete a logged night")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteLogAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteSleepLogCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Compares planned and logged sleep of a week with the week before.
	/// </summary>
	/// <param name="monday">The first day of the week.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the sleep summary of the week; 400 for values that break the input rules; 403 while sleep planning is off.</returns>
	[HttpGet("weeks/{monday}")]
	[EndpointName("getSleepWeek")]
	[EndpointSummary("Read a sleep week")]
	[ProducesResponseType<SleepWeek>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetWeekAsync(DateOnly monday, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetSleepWeekQuery(monday), cancellationToken).ConfigureAwait(false));
	#endregion
}
