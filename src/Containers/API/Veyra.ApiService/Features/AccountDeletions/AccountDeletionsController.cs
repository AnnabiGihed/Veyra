namespace Veyra.ApiService.Features.AccountDeletions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Hosting;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Accounts.CreateChallenge;
using Veyra.Application.Features.Accounts.DeleteAccountByIdentity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets the public web page delete an account for a person who proves the Google account, without any session
///               (ADR-0020).
/// </summary>
/// <param name="sender">Sends requests to their handlers.</param>
[Route("api/v{version:apiVersion}/account-deletions")]
[Tags("Account deletion")]
public sealed class AccountDeletionsController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Creates the one-time value that the Google sign-in of a deletion must carry. It cannot start a session.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the challenge.</returns>
	[HttpPost("challenges")]
	[AllowAnonymous]
	[EnableRateLimiting(RateLimits.AccountDeletion)]
	[ResponseCache(NoStore = true)]
	[EndpointName("createAccountDeletionChallenge")]
	[EndpointSummary("Create an account deletion challenge")]
	[ProducesResponseType<SignInChallenge>(StatusCodes.Status200OK)]
	public async Task<IActionResult> CreateChallengeAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CreateChallengeCommand(ChallengePurpose.AccountDeletion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Deletes the account of the proven Google account with everything it owns. The answer is the same when no account
	/// exists. This cannot be undone.
	/// </summary>
	/// <param name="request">The Google ID token.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 when no account of the Google account is left.</returns>
	[HttpPost]
	[AllowAnonymous]
	[EnableRateLimiting(RateLimits.AccountDeletion)]
	[ResponseCache(NoStore = true)]
	[EndpointName("deleteAccountByIdentity")]
	[EndpointSummary("Delete an account with a Google sign-in")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteAsync(DeleteAccountByIdentityRequest request, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteAccountByIdentityCommand(request.IdToken), cancellationToken).ConfigureAwait(false));
	#endregion
}
