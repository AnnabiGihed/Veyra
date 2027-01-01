namespace Veyra.ApiService.Features.Accounts;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Hosting;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Accounts.ChangeName;
using Veyra.Application.Features.Accounts.ChangePreferences;
using Veyra.Application.Features.Accounts.DeleteAccount;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Accounts.GetAccount;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets a person see, change, export and delete the own account.
/// </summary>
/// <param name="sender">Sends requests to their handlers.</param>
[Route("api/v{version:apiVersion}/account")]
[Tags("Account")]
public sealed class AccountController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Reads the account settings.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the settings.</returns>
	[HttpGet]
	[EndpointName("getAccount")]
	[EndpointSummary("Read the account")]
	[ProducesResponseType<AccountProfile>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetAccountQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Changes the language and the home zone.
	/// </summary>
	/// <param name="request">The new preferences.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the settings.</returns>
	[HttpPut("preferences")]
	[EndpointName("changeAccountPreferences")]
	[EndpointSummary("Change language and home zone")]
	[ProducesResponseType<AccountProfile>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ChangePreferencesAsync(ChangePreferencesRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ChangePreferencesCommand(request.Language.GetValueOrDefault(), request.TimeZoneId), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Changes or removes the name the person is called by.
	/// </summary>
	/// <param name="request">The new name.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the settings.</returns>
	[HttpPut("name")]
	[EndpointName("changeAccountName")]
	[EndpointSummary("Change the name of the person")]
	[ProducesResponseType<AccountProfile>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ChangeNameAsync(ChangeNameRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ChangeNameCommand(request.Name), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Exports everything the server stores about the account, one section per module.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the export.</returns>
	[HttpGet("export")]
	[EnableRateLimiting(RateLimits.AccountAction)]
	[ResponseCache(NoStore = true)]
	[EndpointName("exportAccount")]
	[EndpointSummary("Export all account data")]
	[ProducesResponseType<AccountExport>(StatusCodes.Status200OK)]
	public async Task<IActionResult> ExportAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ExportAccountQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Deletes the account with everything it owns and signs out every device. This cannot be undone.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 when the account is deleted.</returns>
	[HttpDelete]
	[EnableRateLimiting(RateLimits.AccountAction)]
	[EndpointName("deleteAccount")]
	[EndpointSummary("Delete the account")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DeleteAsync(CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new DeleteAccountCommand(), cancellationToken).ConfigureAwait(false));
	#endregion
}
