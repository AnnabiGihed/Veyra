namespace Veyra.ApiService.Features.Retail;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using System.ComponentModel.DataAnnotations;
using Veyra.ApiService.Features.Authentication;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Retail.Administration;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff keep stores, products, sources, prices and imports.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/admin/retail")]
[Tags("Retail administration")]
[Authorize(Policy = AuthenticationExtensions.StaffPolicy)]
public sealed class RetailAdminController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// List stores for staff.
	/// </summary>
	/// <param name="search">Words of a name or address, in any order; case and accents do not matter.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of stores.</returns>
	[HttpGet("stores")]
	[EndpointName("listStoreRecords")]
	[EndpointSummary("List stores for staff")]
	[ProducesResponseType<PageResult<StoreView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListStoreRecordsAsync([FromQuery] string? search, [FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListStoreRecordsQuery(page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize, search), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Reads one store.
	/// </summary>
	/// <param name="id">The store.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The store, or 404.</returns>
	[HttpGet("stores/{id:guid}")]
	[EndpointName("getStoreRecord")]
	[EndpointSummary("Read one store for staff")]
	[ProducesResponseType<StoreView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> GetStoreRecordAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetStoreRecordQuery(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Add a store.
	/// </summary>
	/// <param name="request">The details of the new store.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new store; 400 <c>Retail.Chain.Unknown</c> or <c>Retail.Store.Invalid</c>.</returns>
	[HttpPost("stores")]
	[EndpointName("createStoreRecord")]
	[EndpointSummary("Add a store")]
	[ProducesResponseType<StoreView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateStoreRecordAsync(SaveStoreRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveStoreCommand(null, new StoreDetails(request.ChainId, request.Name, request.Address, request.Latitude, request.Longitude, request.Hours, request.PriceZone, request.IsVerified), null), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change a store.
	/// </summary>
	/// <param name="id">The identifier of the store to change.</param>
	/// <param name="request">The new details and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed store; 400 <c>Retail.Chain.Unknown</c> or <c>Retail.Store.Invalid</c>; 404 <c>Retail.Store.NotFound</c>; 409 <c>Retail.Record.VersionMismatch</c>.</returns>
	[HttpPut("stores/{id:guid}")]
	[EndpointName("updateStoreRecord")]
	[EndpointSummary("Change a store")]
	[ProducesResponseType<StoreView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateStoreRecordAsync(Guid id, SaveStoreRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveStoreCommand(id, new StoreDetails(request.ChainId, request.Name, request.Address, request.Latitude, request.Longitude, request.Hours, request.PriceZone, request.IsVerified), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List products for staff.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of retail products.</returns>
	[HttpGet("products")]
	[EndpointName("listProductRecords")]
	[EndpointSummary("List products for staff")]
	[ProducesResponseType<PageResult<ProductView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListProductRecordsAsync([FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListProductRecordsQuery(page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Add a product.
	/// </summary>
	/// <param name="request">The details of the new product.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the new product; 400 <c>Retail.Product.Invalid</c>; 409 <c>Retail.Product.BarcodeTaken</c>.</returns>
	[HttpPost("products")]
	[EndpointName("createProductRecord")]
	[EndpointSummary("Add a product")]
	[ProducesResponseType<ProductView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> CreateProductRecordAsync(SaveProductRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveProductCommand(null, new ProductDetails(request.ChainId, request.Name, request.Barcode, request.PackQuantity, request.PackUnit, request.IngredientId, request.Aisle, request.Source), null), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Change a product and its mapping.
	/// </summary>
	/// <param name="id">The identifier of the retail product to change.</param>
	/// <param name="request">The new details and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the changed product; 400 <c>Retail.Product.Invalid</c>; 404 <c>Retail.Product.NotFound</c>; 409 <c>Retail.Product.BarcodeTaken</c> or <c>Retail.Record.VersionMismatch</c>.</returns>
	[HttpPut("products/{id:guid}")]
	[EndpointName("updateProductRecord")]
	[EndpointSummary("Change a product and its mapping")]
	[ProducesResponseType<ProductView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UpdateProductRecordAsync(Guid id, SaveProductRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveProductCommand(id, new ProductDetails(request.ChainId, request.Name, request.Barcode, request.PackQuantity, request.PackUnit, request.IngredientId, request.Aisle, request.Source), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List price sources and grants.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with each price source and the decision on its use.</returns>
	[HttpGet("sources")]
	[EndpointName("listPriceSources")]
	[EndpointSummary("List price sources and grants")]
	[ProducesResponseType<PageResult<SourceView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListPriceSourcesAsync([FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListSourcesQuery(page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Record the decision about a source.
	/// </summary>
	/// <param name="name">The source.</param>
	/// <param name="request">The rights decision and its evidence.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the source and the new decision; 400 <c>Retail.Source.Invalid</c>; 404 <c>Retail.Import.SourceUnknown</c>; 409 <c>Retail.Record.VersionMismatch</c>.</returns>
	[HttpPut("sources/{name}")]
	[EndpointName("decidePriceSource")]
	[EndpointSummary("Record the decision about a source")]
	[ProducesResponseType<SourceView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> DecidePriceSourceAsync(string name, SaveSourceGrantRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveSourceGrantCommand(name, new GrantDetails(request.Rights, request.EvidenceReference, request.TermsUrl, request.ExpiresOn), request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List price observations.
	/// </summary>
	/// <param name="status">The status wanted.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of observed prices.</returns>
	[HttpGet("observations")]
	[EndpointName("listPriceObservations")]
	[EndpointSummary("List price observations")]
	[ProducesResponseType<PageResult<ObservationView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListPriceObservationsAsync([FromQuery] ObservationStatus? status, [FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListObservationsQuery(status, page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Add a checked price.
	/// </summary>
	/// <param name="request">The checked price and its proof.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the recorded price; 400 <c>Retail.Price.Invalid</c>; 404 <c>Retail.Store.NotFound</c>.</returns>
	[HttpPost("observations")]
	[EndpointName("addVerifiedPrice")]
	[EndpointSummary("Add a checked price")]
	[ProducesResponseType<ObservationView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> AddVerifiedPriceAsync(SaveVerifiedPriceRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveVerifiedPriceCommand(null, new VerifiedPrice(request.Barcode, request.StoreId, request.PriceZone, request.ChainId, request.Channel, request.PriceEur, request.ObservedAtUtc, request.ConfirmedAtUtc, request.Promotion, request.ProofReference)), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Correct a price observation.
	/// </summary>
	/// <param name="id">The identifier of the price observation to replace.</param>
	/// <param name="request">The correct price and its proof.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the replacing price; 400 <c>Retail.Price.Invalid</c>; 404 <c>Retail.Store.NotFound</c> or <c>Retail.Price.NotFound</c>; 409 <c>Retail.Price.Replaced</c>.</returns>
	[HttpPost("observations/{id:guid}/replacement")]
	[EndpointName("replacePriceObservation")]
	[EndpointSummary("Correct a price observation")]
	[ProducesResponseType<ObservationView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ReplacePriceObservationAsync(Guid id, SaveVerifiedPriceRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveVerifiedPriceCommand(id, new VerifiedPrice(request.Barcode, request.StoreId, request.PriceZone, request.ChainId, request.Channel, request.PriceEur, request.ObservedAtUtc, request.ConfirmedAtUtc, request.Promotion, request.ProofReference)), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List price imports.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a page of import runs.</returns>
	[HttpGet("imports")]
	[EndpointName("listImportRuns")]
	[EndpointSummary("List price imports")]
	[ProducesResponseType<PageResult<ImportRunView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> ListImportRunsAsync([FromQuery, PageNumber] int? page, [FromQuery, Range(1, PageResult<object>.MaximumPageSize)] int? pageSize, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ListImportRunsQuery(page ?? 1, pageSize ?? PageResult<object>.DefaultPageSize), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Queue a failed import to run again.
	/// </summary>
	/// <param name="id">The identifier of the failed import run.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>202 once the retry is queued; 404 <c>Retail.Import.NotFound</c>; 409 <c>Retail.Import.NotFailed</c>.</returns>
	[HttpPost("imports/{id:guid}/retry")]
	[EndpointName("retryImportRun")]
	[EndpointSummary("Queue a failed import to run again")]
	[ProducesResponseType<ImportRunView>(StatusCodes.Status202Accepted)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> RetryImportRunAsync(Guid id, CancellationToken cancellationToken)
	{
		var queued = await Sender.Send(new RetryImportCommand(id), cancellationToken).ConfigureAwait(false);
		return queued.IsSuccess ? Accepted(queued.Value) : HandleFailure(queued);
	}
	#endregion
}
