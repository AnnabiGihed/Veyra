namespace Veyra.ApiService.Features.Privacy;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Privacy.ChangePrivacy;
using Veyra.Application.Features.Privacy.GetPrivacy;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets a person switch features on and off and give or withdraw consent.
/// </summary>
/// <param name="sender">Sends requests to their handlers.</param>
[Route("api/v{version:apiVersion}/privacy")]
[Tags("Privacy")]
public sealed class PrivacyController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Reads the state of every feature and consent.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the state.</returns>
	[HttpGet]
	[EndpointName("getPrivacy")]
	[EndpointSummary("Read features and consents")]
	[ProducesResponseType<PrivacyOverview>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetPrivacyQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Switches a feature on. A feature that processes sensitive data answers 409 until its consent is given.
	/// </summary>
	/// <param name="feature">The feature.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new state.</returns>
	[HttpPut("features/{feature}")]
	[EndpointName("enableFeature")]
	[EndpointSummary("Switch a feature on")]
	[ProducesResponseType<PrivacyOverview>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> EnableFeatureAsync(VeyraFeature feature, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new EnableFeatureCommand(feature), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Switches a feature off and stops its work. Its history stays until the account deletes it.
	/// </summary>
	/// <param name="feature">The feature.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new state.</returns>
	[HttpDelete("features/{feature}")]
	[EndpointName("disableFeature")]
	[EndpointSummary("Switch a feature off")]
	[ProducesResponseType<PrivacyOverview>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DisableFeatureAsync(VeyraFeature feature, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new DisableFeatureCommand(feature), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Records consent for a purpose.
	/// </summary>
	/// <param name="purpose">The purpose.</param>
	/// <param name="request">The version of the text the person read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new state.</returns>
	[HttpPut("consents/{purpose}")]
	[EndpointName("giveConsent")]
	[EndpointSummary("Give consent")]
	[ProducesResponseType<PrivacyOverview>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> GiveConsentAsync(ConsentPurpose purpose, GiveConsentRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GiveConsentCommand(purpose, request.TextVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Withdraws consent and switches off every feature that depends on it.
	/// </summary>
	/// <param name="purpose">The purpose.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new state.</returns>
	[HttpDelete("consents/{purpose}")]
	[EndpointName("withdrawConsent")]
	[EndpointSummary("Withdraw consent")]
	[ProducesResponseType<PrivacyOverview>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> WithdrawConsentAsync(ConsentPurpose purpose, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new WithdrawConsentCommand(purpose), cancellationToken).ConfigureAwait(false));
	#endregion
}
