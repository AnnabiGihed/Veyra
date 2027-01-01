namespace Veyra.ApiService.Features.Catalog;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Authentication;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Operations.ListAudit;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows staff what was changed.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/admin/audit")]
[Tags("Catalog administration")]
[Authorize(Policy = AuthenticationExtensions.StaffPolicy)]
public sealed class AuditController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List staff changes.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The most entries.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of recorded staff actions.</returns>
	[HttpGet]
	[EndpointName("listAuditEntries")]
	[EndpointSummary("List staff changes")]
	[ProducesResponseType<PageResult<AuditEntryView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListAuditEntriesAsync([FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListAuditQuery(page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));
	#endregion
}
