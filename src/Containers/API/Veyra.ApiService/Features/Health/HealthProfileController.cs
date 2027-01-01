namespace Veyra.ApiService.Features.Health;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Health.DeleteWeight;
using Veyra.Application.Features.Health.DeleteWeightGoal;
using Veyra.Application.Features.Health.GetBmi;
using Veyra.Application.Features.Health.GetHealthProfile;
using Veyra.Application.Features.Health.GetWeightGoal;
using Veyra.Application.Features.Health.GetWeightTrend;
using Veyra.Application.Features.Health.ListWeights;
using Veyra.Application.Features.Health.LogWeight;
using Veyra.Application.Features.Health.SaveHealthProfile;
using Veyra.Application.Features.Health.SaveWeightGoal;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves the health profile, weights, the goal and the body mass index.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/health")]
[Tags("Health")]
public sealed class HealthProfileController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Read the health profile.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the health profile; 403 while health tracking is off; 404 <c>Health.Profile.NotFound</c>.</returns>
	[HttpGet("profile")]
	[EndpointName("getHealthProfile")]
	[EndpointSummary("Read the health profile")]
	[ProducesResponseType<HealthProfileView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetHealthProfileAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetHealthProfileQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Save the health profile.
	/// </summary>
	/// <param name="request">The body measures and circumstances used to calculate targets.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the saved profile; 400 for a birth date, height or waist the rules refuse; 403 while health tracking is off; 409 <c>Health.Profile.VersionMismatch</c>.</returns>
	[HttpPut("profile")]
	[EndpointName("saveHealthProfile")]
	[EndpointSummary("Save the health profile")]
	[ProducesResponseType<HealthProfileView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveHealthProfileAsync(SaveHealthProfileRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveHealthProfileCommand(request.ToDetails(), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List weights.
	/// </summary>
	/// <param name="from">The first day of the period.</param>
	/// <param name="to">The last day of the period, included.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of weights; 400 for values that break the input rules; 403 while health tracking is off.</returns>
	[HttpGet("weights")]
	[EndpointName("listWeights")]
	[EndpointSummary("List weights")]
	[ProducesResponseType<IReadOnlyList<WeightView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListWeightsAsync([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListWeightsQuery(from, to), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Log a weight.
	/// </summary>
	/// <param name="request">The weight in kilograms and the day it was measured.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the logged or corrected weight; 400 for a value, date or source identifier the rules refuse, or an operation identifier that is missing or too old; 403 while health tracking is off; 404 <c>Health.Weight.NotFound</c>; 409 <c>Health.Weight.DateTaken</c>, <c>HealthConnect.Record.Deleted</c> or a reused operation identifier.</returns>
	[HttpPost("weights")]
	[EndpointName("logWeight")]
	[EndpointSummary("Log a weight")]
	[ProducesResponseType<WeightView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> LogWeightAsync(LogWeightRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new LogWeightCommand(new WeighIn(request.Date, request.WeightKg, request.Source, request.SourceId), request.OperationId, request.RecordedAtUtc), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Delete a weight.
	/// </summary>
	/// <param name="id">The logged measurement.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the weight is deleted; 403 while health tracking is off; 404 <c>Health.Weight.NotFound</c>.</returns>
	[HttpDelete("weights/{id:guid}")]
	[EndpointName("deleteWeight")]
	[EndpointSummary("Delete a weight")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteWeightAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteWeightCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the weight trend.
	/// </summary>
	/// <param name="from">The first day of the period.</param>
	/// <param name="to">The last day of the period, included.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the trend points; 400 for values that break the input rules; 403 while health tracking is off; 409 <c>Health.Policy.NotApproved</c>.</returns>
	[HttpGet("weights/trend")]
	[EndpointName("getWeightTrend")]
	[EndpointSummary("Read the weight trend")]
	[ProducesResponseType<IReadOnlyList<WeightTrendPoint>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> GetWeightTrendAsync([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetWeightTrendQuery(from, to), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the weight goal.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the weight goal; 403 while health tracking is off; 404 <c>Health.Goal.NotFound</c>.</returns>
	[HttpGet("goal")]
	[EndpointName("getWeightGoal")]
	[EndpointSummary("Read the weight goal")]
	[ProducesResponseType<WeightGoalView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetWeightGoalAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetWeightGoalQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Set the weight goal.
	/// </summary>
	/// <param name="request">The direction and pace wanted.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the saved goal; 400 for a target weight, date or direction that does not fit; 403 while health tracking is off; 409 <c>Health.Policy.NotApproved</c>, <c>Health.Profile.Missing</c>, <c>Health.Weight.Missing</c>, a goal that is too low or a pace that is too fast.</returns>
	[HttpPut("goal")]
	[EndpointName("saveWeightGoal")]
	[EndpointSummary("Set the weight goal")]
	[ProducesResponseType<WeightGoalView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveWeightGoalAsync(SaveWeightGoalRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveWeightGoalCommand(request.Kind, request.TargetWeightKg, request.TargetDate), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Remove the weight goal.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the goal is deleted; 403 while health tracking is off; 404 <c>Health.Goal.NotFound</c>.</returns>
	[HttpDelete("goal")]
	[EndpointName("deleteWeightGoal")]
	[EndpointSummary("Remove the weight goal")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteWeightGoalAsync(CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteWeightGoalCommand(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the body mass index as information.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the body mass index; 403 while health tracking is off; 409 <c>Health.Policy.NotApproved</c>, <c>Health.Profile.Missing</c> or <c>Health.Weight.Missing</c>.</returns>
	[HttpGet("bmi")]
	[EndpointName("getBmi")]
	[EndpointSummary("Read the body mass index as information")]
	[ProducesResponseType<BmiView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> GetBmiAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetBmiQuery(), cancellationToken).ConfigureAwait(false));
	#endregion
}
