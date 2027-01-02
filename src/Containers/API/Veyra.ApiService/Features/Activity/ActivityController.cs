namespace Veyra.ApiService.Features.Activity;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Activity.AcceptReschedule;
using Veyra.Application.Features.Activity.CreateActivityPlan;
using Veyra.Application.Features.Activity.CreateGymRoutine;
using Veyra.Application.Features.Activity.DeleteActivityPlan;
using Veyra.Application.Features.Activity.DeleteGymRoutine;
using Veyra.Application.Features.Activity.DeleteSession;
using Veyra.Application.Features.Activity.EndPause;
using Veyra.Application.Features.Activity.GetActivityDay;
using Veyra.Application.Features.Activity.GetExerciseList;
using Veyra.Application.Features.Activity.GetGymHistory;
using Veyra.Application.Features.Activity.ListActivityPlans;
using Veyra.Application.Features.Activity.ListGymRoutines;
using Veyra.Application.Features.Activity.ListSessions;
using Veyra.Application.Features.Activity.LogSession;
using Veyra.Application.Features.Activity.SaveSteps;
using Veyra.Application.Features.Activity.StartPause;
using Veyra.Application.Features.Activity.UpdateActivityPlan;
using Veyra.Application.Features.Activity.UpdateGymRoutine;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves activity plans, sessions, pauses and steps.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/activity")]
[Tags("Activity")]
public sealed class ActivityController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List planned activities.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the weekly activity slots; 403 while activity tracking is off.</returns>
	[HttpGet("plans")]
	[EndpointName("listActivityPlans")]
	[EndpointSummary("List planned activities")]
	[ProducesResponseType<IReadOnlyList<ActivityPlanView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListActivityPlansAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListActivityPlansQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Plan a weekly activity.
	/// </summary>
	/// <param name="request">The weekday, start, kind and duration of the slot.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new weekly slot; 400 <c>Activity.Plan.Invalid</c> or for values that break the input rules; 403 while activity tracking is off.</returns>
	[HttpPost("plans")]
	[EndpointName("createActivityPlan")]
	[EndpointSummary("Plan a weekly activity")]
	[ProducesResponseType<ActivityPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateActivityPlanAsync(ActivitySlotRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CreateActivityPlanCommand(request.ToSlot()), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change a planned activity.
	/// </summary>
	/// <param name="id">The planned activity.</param>
	/// <param name="request">The new slot and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed slot; 400 <c>Activity.Plan.Invalid</c> or for values that break the input rules; 403 while activity tracking is off; 404 <c>Activity.Plan.NotFound</c>; 409 <c>Activity.Plan.VersionMismatch</c>.</returns>
	[HttpPut("plans/{id:guid}")]
	[EndpointName("updateActivityPlan")]
	[EndpointSummary("Change a planned activity")]
	[ProducesResponseType<ActivityPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateActivityPlanAsync(Guid id, UpdateActivityPlanRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new UpdateActivityPlanCommand(id, request.Slot.ToSlot(), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Accept the suggested new day for a missed activity.
	/// </summary>
	/// <param name="id">The planned activity.</param>
	/// <param name="request">The suggestion.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the moved slot; 403 while activity tracking is off; 404 <c>Activity.Plan.NotFound</c>; 409 <c>Activity.Reschedule.Stale</c> when the suggestion no longer fits.</returns>
	[HttpPost("plans/{id:guid}/reschedule")]
	[EndpointName("acceptActivityReschedule")]
	[EndpointSummary("Accept the suggested new day for a missed activity")]
	[ProducesResponseType<ActivityPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> AcceptActivityRescheduleAsync(Guid id, AcceptRescheduleRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new AcceptRescheduleCommand(id, request.MissedOn, request.SuggestedOn), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Remove a planned activity.
	/// </summary>
	/// <param name="id">The planned activity.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the weekly slot is deleted; 403 while activity tracking is off; 404 <c>Activity.Plan.NotFound</c>.</returns>
	[HttpDelete("plans/{id:guid}")]
	[EndpointName("deleteActivityPlan")]
	[EndpointSummary("Remove a planned activity")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteActivityPlanAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteActivityPlanCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List gym exercises.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the exercises and ready workouts, named in the language of the account; 403 while activity tracking is off.</returns>
	[HttpGet("exercises")]
	[EndpointName("listGymExercises")]
	[EndpointSummary("List gym exercises")]
	[ProducesResponseType<ExerciseListView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListGymExercisesAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetExerciseListQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Get the gym history.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with each exercise as it was last done and the latest gym sessions; 403 while activity tracking is off.</returns>
	[HttpGet("gym-history")]
	[EndpointName("getGymHistory")]
	[EndpointSummary("Get the gym history")]
	[ProducesResponseType<GymHistoryView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetGymHistoryAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetGymHistoryQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List gym routines.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the saved routines, the oldest first; 403 while activity tracking is off.</returns>
	[HttpGet("gym-routines")]
	[EndpointName("listGymRoutines")]
	[EndpointSummary("List gym routines")]
	[ProducesResponseType<IReadOnlyList<GymRoutineView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListGymRoutinesAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListGymRoutinesQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Save a new gym routine.
	/// </summary>
	/// <param name="request">The name, note and exercises of the routine.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new routine; 400 <c>Activity.Routine.Invalid</c>, <c>Activity.Routine.Limit</c>, <c>Activity.Exercise.Unknown</c> or for values that break the input rules; 403 while activity tracking is off.</returns>
	[HttpPost("gym-routines")]
	[EndpointName("createGymRoutine")]
	[EndpointSummary("Save a new gym routine")]
	[ProducesResponseType<GymRoutineView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> CreateGymRoutineAsync(GymRoutineRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CreateGymRoutineCommand(request.ToContent()), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change a gym routine.
	/// </summary>
	/// <param name="id">The routine.</param>
	/// <param name="request">The new content and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed routine; 400 <c>Activity.Routine.Invalid</c>, <c>Activity.Exercise.Unknown</c> or for values that break the input rules; 403 while activity tracking is off; 404 <c>Activity.Routine.NotFound</c>; 409 <c>Activity.Routine.VersionMismatch</c>.</returns>
	[HttpPut("gym-routines/{id:guid}")]
	[EndpointName("updateGymRoutine")]
	[EndpointSummary("Change a gym routine")]
	[ProducesResponseType<GymRoutineView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateGymRoutineAsync(Guid id, UpdateGymRoutineRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new UpdateGymRoutineCommand(id, request.Routine.ToContent(), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Delete a gym routine.
	/// </summary>
	/// <param name="id">The routine.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the routine is deleted, while its workouts stay; 403 while activity tracking is off; 404 <c>Activity.Routine.NotFound</c>; 409 <c>Persistence.Concurrency</c> when it was changed at the same moment.</returns>
	[HttpDelete("gym-routines/{id:guid}")]
	[EndpointName("deleteGymRoutine")]
	[EndpointSummary("Delete a gym routine")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteGymRoutineAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteGymRoutineCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List done activities.
	/// </summary>
	/// <param name="from">The first day of the period.</param>
	/// <param name="to">The last day of the period, included.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of done activities; 400 for values that break the input rules; 403 while activity tracking is off.</returns>
	[HttpGet("sessions")]
	[EndpointName("listActivitySessions")]
	[EndpointSummary("List done activities")]
	[ProducesResponseType<IReadOnlyList<SessionView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListActivitySessionsAsync([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListSessionsQuery(from, to), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Log a done activity.
	/// </summary>
	/// <param name="request">What was done, when, and the slot it fulfils when there is one.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the logged or corrected session; 400 <c>Activity.Session.Invalid</c>, <c>Activity.Exercises.Invalid</c>, <c>Activity.Exercise.Unknown</c>, an operation identifier that is missing or too old, or values that break the input rules; 403 while activity tracking is off; 404 <c>Activity.Session.NotFound</c> or <c>Activity.Plan.NotFound</c>; 409 <c>HealthConnect.Record.Deleted</c> or a reused operation identifier.</returns>
	[HttpPost("sessions")]
	[EndpointName("logActivitySession")]
	[EndpointSummary("Log a done activity")]
	[ProducesResponseType<SessionView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> LogActivitySessionAsync(LogSessionRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new LogSessionCommand(new DoneActivity(request.Kind, request.Minutes, request.StartedAtUtc, request.Source, request.SourceId, request.PlanId, request.Exercises is { Count: > 0 } exercises ? exercises : null), request.OperationId, request.RecordedAtUtc), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Delete a done activity.
	/// </summary>
	/// <param name="id">The logged session.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the session is deleted; 403 while activity tracking is off; 404 <c>Activity.Session.NotFound</c>.</returns>
	[HttpDelete("sessions/{id:guid}")]
	[EndpointName("deleteActivitySession")]
	[EndpointSummary("Delete a done activity")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteActivitySessionAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteSessionCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Pause activity.
	/// </summary>
	/// <param name="request">Why and from when; without a last day the pause runs until it is ended.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new pause; 400 <c>Activity.Pause.Invalid</c>, an operation identifier that is missing or too old, or values that break the input rules; 403 while activity tracking is off; 409 <c>Activity.Pause.Open</c> or a reused operation identifier.</returns>
	[HttpPost("pauses")]
	[EndpointName("startActivityPause")]
	[EndpointSummary("Pause activity")]
	[ProducesResponseType<PauseView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> StartActivityPauseAsync(StartPauseRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new StartPauseCommand(new PausePeriod(request.Reason, request.From, request.To), request.OperationId, request.RecordedAtUtc), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// End the running pause.
	/// </summary>
	/// <param name="request">The last day that was still paused.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the ended pause; 400 <c>Activity.Pause.Invalid</c> for an end before the start; 403 while activity tracking is off; 404 <c>Activity.Pause.NotFound</c> when none is open.</returns>
	[HttpPost("pauses/end")]
	[EndpointName("endActivityPause")]
	[EndpointSummary("End the running pause")]
	[ProducesResponseType<PauseView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> EndActivityPauseAsync(EndPauseRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new EndPauseCommand(request.LastDay), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the activity of a day.
	/// </summary>
	/// <param name="date">The local date to show; a new day for a missed activity is proposed only for today.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the planned and done activities of the date; 403 while activity tracking is off.</returns>
	[HttpGet("days/{date}")]
	[EndpointName("getActivityDay")]
	[EndpointSummary("Read the activity of a day")]
	[ProducesResponseType<ActivityDayView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetActivityDayAsync(DateOnly date, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetActivityDayQuery(date), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Record the steps of a day.
	/// </summary>
	/// <param name="date">The local date the steps were walked.</param>
	/// <param name="request">The number of steps and where it comes from.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the steps of the date; 400 <c>Activity.Steps.Invalid</c> or for values that break the input rules; 403 while activity tracking is off.</returns>
	[HttpPut("steps/{date}")]
	[EndpointName("saveSteps")]
	[EndpointSummary("Record the steps of a day")]
	[ProducesResponseType<StepsView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveStepsAsync(DateOnly date, SaveStepsRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveStepsCommand(date, request.Steps, request.Source, request.SourceId), cancellationToken).ConfigureAwait(false));
	#endregion
}
