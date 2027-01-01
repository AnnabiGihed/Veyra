namespace Veyra.ApiService.Features.Health;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Health.ApplyGuidance;
using Veyra.Application.Features.Health.EndGuidance;
using Veyra.Application.Features.Health.GuidanceExclusionList;
using Veyra.Application.Features.Health.ListGuidance;
using Veyra.Application.Features.Health.PreviewGuidance;
using Veyra.Application.Features.Health.RecordGuidance;
using Veyra.Application.Features.Health.ReviseGuidance;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves professional guidance.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/health/guidance")]
[Tags("Health")]
public sealed class GuidanceController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List professional guidance.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the recorded professional guidance; 403 while professional guidance is off.</returns>
	[HttpGet]
	[EndpointName("listGuidance")]
	[EndpointSummary("List professional guidance")]
	[ProducesResponseType<IReadOnlyList<GuidanceView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListGuidanceAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListGuidanceQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Lists what guidance can ask to avoid; an ingredient can also be named by its identifier.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The vocabulary.</returns>
	[HttpGet("exclusions")]
	[EndpointName("listGuidanceExclusions")]
	[EndpointSummary("List what guidance can exclude")]
	[ProducesResponseType<IReadOnlyList<GuidanceExclusionEntry>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListGuidanceExclusionsAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetGuidanceExclusionsQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Record guidance as a draft.
	/// </summary>
	/// <param name="request">The advice as received from the professional.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the recorded guidance; 400 <c>Health.Guidance.ContentInvalid</c>, an unknown exclusion term or values that break the input rules; 403 while professional guidance is off.</returns>
	[HttpPost]
	[EndpointName("recordGuidance")]
	[EndpointSummary("Record guidance as a draft")]
	[ProducesResponseType<GuidanceView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> RecordGuidanceAsync(GuidanceRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new RecordGuidanceCommand(request.ToContent()), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Save a new version.
	/// </summary>
	/// <param name="id">The guidance record.</param>
	/// <param name="request">The advice of the new version and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the guidance and its new version; 400 <c>Health.Guidance.ContentInvalid</c>, an unknown exclusion term or values that break the input rules; 403 while professional guidance is off; 404 <c>Health.Guidance.NotFound</c>; 409 <c>Health.Guidance.Ended</c> or <c>Health.Guidance.VersionMismatch</c>.</returns>
	[HttpPut("{id:guid}")]
	[EndpointName("reviseGuidance")]
	[EndpointSummary("Save a new version")]
	[ProducesResponseType<GuidanceView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ReviseGuidanceAsync(Guid id, ReviseGuidanceRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ReviseGuidanceCommand(id, request.Content.ToContent(), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Preview the effect on targets.
	/// </summary>
	/// <param name="id">The guidance record whose newest version is previewed.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with what applying the guidance would change; 403 while professional guidance is off; 404 <c>Health.Guidance.NotFound</c>; 409 <c>Health.Policy.NotApproved</c>, <c>Health.Profile.Missing</c> or <c>Health.Weight.Missing</c>.</returns>
	[HttpPost("{id:guid}/preview")]
	[EndpointName("previewGuidance")]
	[EndpointSummary("Preview the effect on targets")]
	[ProducesResponseType<GuidancePreview>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> PreviewGuidanceAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new PreviewGuidanceQuery(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Put the newest version in force.
	/// </summary>
	/// <param name="id">The guidance record to apply.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the applied guidance; 403 while professional guidance is off; 404 <c>Health.Guidance.NotFound</c>; 409 <c>Health.Guidance.Ended</c>, <c>Health.Policy.NotApproved</c>, missing health data or guidance outside the policy bounds.</returns>
	[HttpPost("{id:guid}/application")]
	[EndpointName("applyGuidance")]
	[EndpointSummary("Put the newest version in force")]
	[ProducesResponseType<GuidanceView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ApplyGuidanceAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ApplyGuidanceCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// End guidance.
	/// </summary>
	/// <param name="id">The guidance record that no longer applies.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the ended guidance; 403 while professional guidance is off; 404 <c>Health.Guidance.NotFound</c>; 409 <c>Health.Guidance.Ended</c>.</returns>
	[HttpPost("{id:guid}/end")]
	[EndpointName("endGuidance")]
	[EndpointSummary("End guidance")]
	[ProducesResponseType<GuidanceView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> EndGuidanceAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new EndGuidanceCommand(id), cancellationToken).ConfigureAwait(false));
	#endregion
}
