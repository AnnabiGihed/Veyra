namespace Veyra.ApiService.Features.HealthConnect;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.HealthConnect.ImportHealthData;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves imports from Health Connect.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/health-connect")]
[Tags("Health Connect")]
public sealed class HealthConnectController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Import a batch of records.
	/// </summary>
	/// <param name="request">The records read on the phone.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with what was imported and skipped; 400 for values that break the input rules; 403 while Health Connect is off.</returns>
	[HttpPost("imports")]
	[EndpointName("importHealthData")]
	[EndpointSummary("Import a batch of records")]
	[ProducesResponseType<ImportTally>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ImportHealthDataAsync(HealthBatch request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ImportHealthDataCommand(request), cancellationToken).ConfigureAwait(false));
	#endregion
}
