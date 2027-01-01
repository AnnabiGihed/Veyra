namespace Veyra.ApiService.Features.Setup;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Setup;
using Veyra.Application.Features.Setup.GetSetup;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Serves what the account still has to fill in.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/setup")]
[Tags("Setup")]
public sealed class SetupController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List the unfinished setup steps of the features that are on.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the steps in the order to ask them.</returns>
	[HttpGet]
	[EndpointName("getSetup")]
	[EndpointSummary("List the unfinished setup steps of the features that are on")]
	[ProducesResponseType<SetupView>(StatusCodes.Status200OK)]
	public async Task<IActionResult> GetSetupAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetSetupQuery(), cancellationToken).ConfigureAwait(false));
	#endregion
}
