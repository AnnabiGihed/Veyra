namespace Veyra.ApiService.Features.Routines;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Routines;
using Veyra.Application.Features.Routines.ArchiveRoutineTask;
using Veyra.Application.Features.Routines.CreateRoutineTask;
using Veyra.Application.Features.Routines.ListRoutineTasks;
using Veyra.Application.Features.Routines.ReorderRoutineTasks;
using Veyra.Application.Features.Routines.UpdateRoutineTask;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Manages the morning and evening routine.
/// </summary>
/// <param name="sender">Sends requests to their handlers.</param>
[Route("api/v{version:apiVersion}/routines/tasks")]
[Tags("Routines")]
public sealed class RoutinesController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Lists the routine.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the routine tasks; 403 while routines are off.</returns>
	[HttpGet]
	[EndpointName("listRoutineTasks")]
	[EndpointSummary("List routine tasks")]
	[ProducesResponseType<IReadOnlyList<RoutineTaskView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListRoutineTasksQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Adds a task to the routine.
	/// </summary>
	/// <param name="request">The new routine task.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new task; 400 for details or dependencies the routine rules refuse; 403 while routines are off; 409 <c>Routines.Task.LimitReached</c>.</returns>
	[HttpPost]
	[EndpointName("createRoutineTask")]
	[EndpointSummary("Add a routine task")]
	[ProducesResponseType<RoutineTaskView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateAsync(RoutineTaskRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CreateRoutineTaskCommand(request.ToDetails()), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Changes a task.
	/// </summary>
	/// <param name="id">The identifier of the routine task to change.</param>
	/// <param name="request">The details.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed task; 400 for details or dependencies the routine rules refuse; 403 while routines are off; 404 <c>Routines.Task.NotFound</c>.</returns>
	[HttpPut("{id:guid}")]
	[EndpointName("updateRoutineTask")]
	[EndpointSummary("Change a routine task")]
	[ProducesResponseType<RoutineTaskView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateAsync(Guid id, RoutineTaskRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new UpdateRoutineTaskCommand(id, request.ToDetails()), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Archives a task. Tasks that depend on it answer 409.
	/// </summary>
	/// <param name="id">The identifier of the routine task to archive.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once archived; 403 while routines are off; 404 <c>Routines.Task.NotFound</c>; 409 <c>Routines.Task.HasDependents</c>.</returns>
	[HttpDelete("{id:guid}")]
	[EndpointName("archiveRoutineTask")]
	[EndpointSummary("Remove a routine task")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ArchiveAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new ArchiveRoutineTaskCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Sets the order of all active tasks.
	/// </summary>
	/// <param name="request">The order.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the tasks in their new order; 400 <c>Routines.Task.OrderIncomplete</c> or for values that break the input rules; 403 while routines are off.</returns>
	[HttpPut("order")]
	[EndpointName("reorderRoutineTasks")]
	[EndpointSummary("Order the routine")]
	[ProducesResponseType<IReadOnlyList<RoutineTaskView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ReorderAsync(ReorderRoutineTasksRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ReorderRoutineTasksCommand(request.Ids), cancellationToken).ConfigureAwait(false));
	#endregion
}
