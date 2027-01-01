namespace Veyra.ApiService.Features.Health;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Health.AnswerCheckIn;
using Veyra.Application.Features.Health.GetCheckIn;
using Veyra.Application.Features.Health.SaveCheckInPreference;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves the optional health check-ins.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/health/check-ins")]
[Tags("Health")]
public sealed class CheckInsController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Read the check-in.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the check-in settings and whether one is due; 403 while health tracking is off.</returns>
	[HttpGet]
	[EndpointName("getCheckIn")]
	[EndpointSummary("Read the check-in")]
	[ProducesResponseType<CheckInView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetCheckInAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetCheckInQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Save the check-in preference.
	/// </summary>
	/// <param name="request">Whether and how often the person wants to be asked.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the saved check-in settings; 400 <c>Health.CheckIn.IntervalInvalid</c> or for values that break the input rules; 403 while health tracking is off.</returns>
	[HttpPut("preference")]
	[EndpointName("saveCheckInPreference")]
	[EndpointSummary("Save the check-in preference")]
	[ProducesResponseType<CheckInView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveCheckInPreferenceAsync(SaveCheckInPreferenceRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveCheckInPreferenceCommand(request.IsEnabled, request.IntervalMonths, request.Topics), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Answer a check-in.
	/// </summary>
	/// <param name="request">The answer to the current question.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the check-in after the answer; 400 <c>Health.CheckIn.AnswerInvalid</c> or for values that break the input rules; 403 while health tracking is off.</returns>
	[HttpPost("answer")]
	[EndpointName("answerCheckIn")]
	[EndpointSummary("Answer a check-in")]
	[ProducesResponseType<CheckInView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> AnswerCheckInAsync(AnswerCheckInRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new AnswerCheckInCommand(request.Topic, request.Outcome, request.PlannedOn, request.Notes ?? []), cancellationToken).ConfigureAwait(false));
	#endregion
}
