namespace Veyra.ApiService.Features.Health;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Health.ConfirmTarget;
using Veyra.Application.Features.Health.GetCurrentTarget;
using Veyra.Application.Features.Health.GetTargetSuggestion;
using Veyra.Application.Features.Health.ProposeTarget;
using Veyra.Application.Features.Health.RejectTarget;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves nutrition targets, which change only by confirmation.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/health/targets")]
[Tags("Health")]
public sealed class TargetsController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Read the confirmed target.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the confirmed target; 403 while health tracking is off; 404 <c>Health.Target.NotFound</c>; 409 <c>Health.Policy.NotApproved</c>.</returns>
	[HttpGet("current")]
	[EndpointName("getCurrentTarget")]
	[EndpointSummary("Read the confirmed target")]
	[ProducesResponseType<TargetView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> GetCurrentTargetAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetCurrentTargetQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Calculate and propose targets.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a proposed target to confirm or reject; 403 while health tracking is off; 409 <c>Health.Policy.NotApproved</c>, <c>Health.Profile.Missing</c> or <c>Health.Weight.Missing</c>.</returns>
	[HttpPost("proposals")]
	[EndpointName("proposeTarget")]
	[EndpointSummary("Calculate and propose targets")]
	[ProducesResponseType<TargetProposalView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ProposeTargetAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ProposeTargetCommand(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Confirm a proposal.
	/// </summary>
	/// <param name="id">The proposed target that becomes the confirmed one.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the confirmed target; 403 while health tracking is off; 404 <c>Health.Target.NotFound</c>; 409 <c>Health.Target.NotProposed</c>, <c>Health.Target.InputsChanged</c> or <c>Health.Policy.NotApproved</c>.</returns>
	[HttpPost("proposals/{id:guid}/confirm")]
	[EndpointName("confirmTarget")]
	[EndpointSummary("Confirm a proposal")]
	[ProducesResponseType<TargetView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ConfirmTargetAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ConfirmTargetCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Reject a proposal.
	/// </summary>
	/// <param name="id">The proposed target that is turned down.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once rejected; 403 while health tracking is off; 404 <c>Health.Target.NotFound</c>; 409 <c>Health.Target.NotProposed</c>.</returns>
	[HttpPost("proposals/{id:guid}/rejection")]
	[EndpointName("rejectTarget")]
	[EndpointSummary("Reject a proposal")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> RejectTargetAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new RejectTargetCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the adaptive suggestion.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with an adapted target when one is suggested, otherwise with none; 403 while health tracking is off; 409 <c>Health.Policy.NotApproved</c>, <c>Health.Profile.Missing</c> or <c>Health.Weight.Missing</c>.</returns>
	[HttpGet("suggestion")]
	[EndpointName("getTargetSuggestion")]
	[EndpointSummary("Read the adaptive suggestion")]
	[ProducesResponseType<TargetSuggestionView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> GetTargetSuggestionAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetTargetSuggestionQuery(), cancellationToken).ConfigureAwait(false));
	#endregion
}
