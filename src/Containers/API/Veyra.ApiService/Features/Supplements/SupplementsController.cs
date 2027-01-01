namespace Veyra.ApiService.Features.Supplements;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Supplements;
using Veyra.Application.Features.Supplements.ArchiveSupplement;
using Veyra.Application.Features.Supplements.CreateSupplement;
using Veyra.Application.Features.Supplements.GetSupplementDay;
using Veyra.Application.Features.Supplements.ListSupplements;
using Veyra.Application.Features.Supplements.MarkDose;
using Veyra.Application.Features.Supplements.UpdateSupplement;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves supplement and medication tracking, which is informational.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/supplements")]
[Tags("Supplements")]
public sealed class SupplementsController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List items.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the supplements and medication; 403 while supplements are off.</returns>
	[HttpGet]
	[EndpointName("listSupplements")]
	[EndpointSummary("List items")]
	[ProducesResponseType<IReadOnlyList<SupplementView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListSupplementsAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListSupplementsQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Add an item.
	/// </summary>
	/// <param name="request">The name, dose and times of the supplement or medication.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new entry; 400 <c>Supplement.Invalid</c> or for values that break the input rules; 403 while supplements are off.</returns>
	[HttpPost]
	[EndpointName("createSupplement")]
	[EndpointSummary("Add an item")]
	[ProducesResponseType<SupplementView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateSupplementAsync(SupplementRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new CreateSupplementCommand(request.ToDetails()), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change an item.
	/// </summary>
	/// <param name="id">The supplement or medication.</param>
	/// <param name="request">The new description and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed entry; 400 <c>Supplement.Invalid</c> or for values that break the input rules; 403 while supplements are off; 404 <c>Supplement.NotFound</c>; 409 <c>Supplement.VersionMismatch</c>.</returns>
	[HttpPut("{id:guid}")]
	[EndpointName("updateSupplement")]
	[EndpointSummary("Change an item")]
	[ProducesResponseType<SupplementView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateSupplementAsync(Guid id, UpdateSupplementRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new UpdateSupplementCommand(id, request.Item.ToDetails(), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Archive an item.
	/// </summary>
	/// <param name="id">The supplement or medication to stop tracking.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once archived; 403 while supplements are off; 404 <c>Supplement.NotFound</c>.</returns>
	[HttpDelete("{id:guid}")]
	[EndpointName("archiveSupplement")]
	[EndpointSummary("Archive an item")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ArchiveSupplementAsync(Guid id, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new ArchiveSupplementCommand(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the doses of a day.
	/// </summary>
	/// <param name="date">The local date to show.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the doses of the date and their marks; 403 while supplements are off.</returns>
	[HttpGet("days/{date}")]
	[EndpointName("getSupplementDay")]
	[EndpointSummary("Read the doses of a day")]
	[ProducesResponseType<IReadOnlyList<PlannedDoseView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetSupplementDayAsync(DateOnly date, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetSupplementDayQuery(date), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Record a dose.
	/// </summary>
	/// <param name="id">The supplement or medication.</param>
	/// <param name="date">The local date of the dose.</param>
	/// <param name="slot">The scheduled time of the dose on that date.</param>
	/// <param name="request">What happened to the dose.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 once the dose is marked; 400 for values that break the input rules; 403 while supplements are off; 404 <c>Supplement.NotFound</c> or <c>Supplement.Dose.NotPlanned</c>.</returns>
	[HttpPut("{id:guid}/doses/{date}/{slot}")]
	[EndpointName("markDose")]
	[EndpointSummary("Record a dose")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> MarkDoseAsync(Guid id, DateOnly date, TimeOnly slot, MarkDoseRequest request, CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new MarkDoseCommand(id, date, slot, request.Status), cancellationToken).ConfigureAwait(false));
	#endregion
}
