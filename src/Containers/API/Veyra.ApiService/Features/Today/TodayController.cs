namespace Veyra.ApiService.Features.Today;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Today;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves the overview of a day.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/today")]
[Tags("Today")]
public sealed class TodayController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Read a day across the modules that are on.
	/// </summary>
	/// <param name="date">The date, or nothing for today in the home zone.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the day.</returns>
	[HttpGet]
	[EndpointName("getToday")]
	[EndpointSummary("Read a day across the modules that are on")]
	[ProducesResponseType<TodayView>(StatusCodes.Status200OK)]
	public async Task<IActionResult> GetTodayAsync([FromQuery] DateOnly? date, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetTodayQuery(date), cancellationToken).ConfigureAwait(false));
	#endregion
}
