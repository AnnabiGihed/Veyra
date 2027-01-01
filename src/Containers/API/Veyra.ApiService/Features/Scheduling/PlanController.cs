namespace Veyra.ApiService.Features.Scheduling;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Scheduling;
using Veyra.Application.Features.Scheduling.CompleteOccurrence;
using Veyra.Application.Features.Scheduling.ConfirmProposal;
using Veyra.Application.Features.Scheduling.CreateProposal;
using Veyra.Application.Features.Scheduling.GetAlarms;
using Veyra.Application.Features.Scheduling.GetPlan;
using Veyra.Application.Features.Scheduling.GetPlanDay;
using Veyra.Application.Features.Scheduling.GetProposal;
using Veyra.Application.Features.Scheduling.PreviewLateNight;
using Veyra.Application.Features.Scheduling.PreviewRunningLate;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes, confirms and reads the schedule plan and its alarms.
/// </summary>
/// <param name="sender">Sends requests to their handlers.</param>
[Route("api/v{version:apiVersion}/schedule")]
[Tags("Schedule")]
public sealed class PlanController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Calculates fourteen days and replaces the open proposal.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a new plan proposal to review; 403 while sleep planning is off; 404 <c>Sleep.Profile.NotFound</c>.</returns>
	[HttpPost("proposals")]
	[EndpointName("createProposal")]
	[EndpointSummary("Propose a schedule")]
	[ProducesResponseType<ProposalView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateProposalAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CreateProposalCommand(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Reads a proposal with its differences.
	/// </summary>
	/// <param name="id">The proposal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the proposal and its differences from the confirmed plan; 403 while sleep planning is off; 404 <c>Schedule.Proposal.NotFound</c>.</returns>
	[HttpGet("proposals/{id:guid}")]
	[EndpointName("getProposal")]
	[EndpointSummary("Read a proposal")]
	[ProducesResponseType<ProposalView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetProposalAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetProposalQuery(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Makes a reviewed proposal the plan in force.
	/// </summary>
	/// <param name="id">The proposal.</param>
	/// <param name="request">What was reviewed.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the confirmed plan; 403 while sleep planning is off; 404 <c>Schedule.Proposal.NotFound</c> or <c>Sleep.Profile.NotFound</c>; 409 when the proposal is not open, expired, of another version or based on changed inputs, or <c>Schedule.Conflicts.NotAccepted</c>.</returns>
	[HttpPost("proposals/{id:guid}/confirm")]
	[EndpointName("confirmProposal")]
	[EndpointSummary("Confirm a proposal")]
	[ProducesResponseType<PlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ConfirmProposalAsync(Guid id, ConfirmProposalRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ConfirmProposalCommand(id, new ProposalConfirmation(request.ExpectedVersion, request.AcceptConflicts == true)), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Reads the plan in force.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the confirmed plan; 403 while sleep planning is off; 404 <c>Schedule.Plan.NotFound</c>.</returns>
	[HttpGet("plan")]
	[EndpointName("getPlan")]
	[EndpointSummary("Read the plan")]
	[ProducesResponseType<PlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetPlanAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetPlanQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Reads the alarms that are still to ring; revision zero without a plan.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the alarms of the confirmed plan; 403 while sleep planning is off.</returns>
	[HttpGet("alarms")]
	[EndpointName("getAlarms")]
	[EndpointSummary("Read the alarms")]
	[ProducesResponseType<AlarmSchedule>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetAlarmsAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetAlarmsQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Reads one date of the plan in force.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the plan of the date; 403 while sleep planning is off; 404 <c>Schedule.Plan.NotFound</c> or <c>Schedule.Day.NotFound</c>.</returns>
	[HttpGet("days/{date}")]
	[EndpointName("getPlanDay")]
	[EndpointSummary("Read a planned day")]
	[ProducesResponseType<PlanDayView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetDayAsync(DateOnly date, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetPlanDayQuery(date), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Checks a task off or back on; the phone may send it again.
	/// </summary>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="request">The action.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once recorded; 400 for an operation identifier that is missing or too old; 403 while sleep planning or routines are off; 404 <c>Schedule.Occurrence.NotFound</c>; 409 <c>Schedule.Occurrence.Replaced</c> or a reused operation identifier.</returns>
	[HttpPost("occurrences/{stableId:guid}/completion")]
	[EndpointName("completeOccurrence")]
	[EndpointSummary("Check off a routine task")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CompleteAsync(Guid stableId, CompletionRequest request, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new CompleteOccurrenceCommand(new OccurrenceCompletion(stableId, request.IsCompleted), request.OperationId, request.RecordedAtUtc), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Recalculates the rest of a morning; stores nothing and moves no alarm.
	/// </summary>
	/// <param name="request">The delay.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a preview of the morning after the delay, without saving it; 400 for values that break the input rules; 403 while sleep planning is off; 404 <c>Schedule.Plan.NotFound</c> or <c>Schedule.Day.NotFound</c>.</returns>
	[HttpPost("running-late")]
	[EndpointName("previewRunningLate")]
	[EndpointSummary("Preview a late morning")]
	[ProducesResponseType<LateMorning>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> RunningLateAsync(RunningLateRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new PreviewRunningLateQuery(request.Date, request.MinutesLate), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Shows the sleep lost by going to bed at a moment; the alarm stays.
	/// </summary>
	/// <param name="at">The moment of going to bed.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a preview of the next morning after a late night, without saving it; 403 while sleep planning is off; 404 <c>Schedule.Plan.NotFound</c> or <c>Schedule.Alarm.NotFound</c>.</returns>
	[HttpGet("late-night")]
	[EndpointName("previewLateNight")]
	[EndpointSummary("Preview a late night")]
	[ProducesResponseType<LateNight>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> LateNightAsync([FromQuery] DateTimeOffset at, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new PreviewLateNightQuery(at), cancellationToken).ConfigureAwait(false));
	#endregion
}
