namespace Veyra.ApiService.Features.Sessions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Hosting;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Accounts.CreateChallenge;
using Veyra.Application.Features.Accounts.RefreshSession;
using Veyra.Application.Features.Accounts.SignIn;
using Veyra.Application.Features.Accounts.SignOut;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Signs devices in and out.
/// </summary>
/// <param name="sender">Sends requests to their handlers.</param>
[Route("api/v{version:apiVersion}/sessions")]
[Tags("Sessions")]
public sealed class SessionsController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Creates the one-time value that a Google sign-in must carry.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the challenge.</returns>
	[HttpPost("challenges")]
	[AllowAnonymous]
	[EnableRateLimiting(RateLimits.SignIn)]
	[ResponseCache(NoStore = true)]
	[EndpointName("createSignInChallenge")]
	[EndpointSummary("Create a sign-in challenge")]
	[ProducesResponseType<SignInChallenge>(StatusCodes.Status200OK)]
	public async Task<IActionResult> CreateChallengeAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CreateChallengeCommand(ChallengePurpose.SignIn), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Exchanges a Google ID token for a device session. Every refusal gives the same answer.
	/// </summary>
	/// <param name="request">The Google ID token.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the session tokens.</returns>
	[HttpPost]
	[AllowAnonymous]
	[EnableRateLimiting(RateLimits.SignIn)]
	[ResponseCache(NoStore = true)]
	[EndpointName("createSession")]
	[EndpointSummary("Sign in with Google")]
	[ProducesResponseType<SessionTokens>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateAsync(CreateSessionRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SignInCommand(request.IdToken), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Exchanges a refresh token for new session tokens. A 409 means that another refresh came first: use its tokens and never repeat the old one, because a repeated token can end the device session.
	/// </summary>
	/// <param name="request">The refresh token.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the session tokens.</returns>
	[HttpPost("refresh")]
	[AllowAnonymous]
	[EnableRateLimiting(RateLimits.SignIn)]
	[ResponseCache(NoStore = true)]
	[EndpointName("refreshSession")]
	[EndpointSummary("Refresh a session")]
	[ProducesResponseType<SessionTokens>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> RefreshAsync(RefreshSessionRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new RefreshSessionCommand(request.RefreshToken), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Signs out the device of the request at once. Other devices stay signed in.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 when the device is signed out.</returns>
	[HttpDelete("current")]
	[EndpointName("deleteCurrentSession")]
	[EndpointSummary("Sign out this device")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteCurrentAsync(CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new SignOutCommand(), cancellationToken).ConfigureAwait(false));
	#endregion
}
