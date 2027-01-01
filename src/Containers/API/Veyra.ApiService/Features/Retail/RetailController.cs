namespace Veyra.ApiService.Features.Retail;

using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using System.ComponentModel.DataAnnotations;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Retail.FindProduct;
using Veyra.Application.Features.Retail.SearchStores;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves stores and products.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/retail")]
[Tags("Retail")]
public sealed class RetailController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Find stores near a position, or by words of their name or address.
	/// </summary>
	/// <remarks>
	/// Give either latitude and longitude, optionally with a radius (nearest first, 10 km when no radius is given), or
	/// search (by name, without distances). At most 100 stores are returned.
	/// </remarks>
	/// <param name="latitude">The latitude; used for this answer only.</param>
	/// <param name="longitude">The longitude.</param>
	/// <param name="radiusKm">The radius in kilometres, only with a position.</param>
	/// <param name="search">Words of a name or address (municipality, postcode) in any order, at least 2 characters; case and accents do not matter.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the stores found; 400 <c>Retail.Store.SearchInvalid</c>; 403 while shopping is off.</returns>
	[HttpGet("stores")]
	[EndpointName("searchStores")]
	[EndpointSummary("Find stores near a position or by name or address")]
	[ProducesResponseType<StoreSearchView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> SearchStoresAsync(
		[FromQuery] double? latitude,
		[FromQuery] double? longitude,
		[FromQuery, Range(1, 50)] double? radiusKm,
		[FromQuery, StringLength(StoreDetails.MaximumAddressLength, MinimumLength = 2)] string? search,
		CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SearchStoresQuery(latitude, longitude, radiusKm, search), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Find a product by barcode.
	/// </summary>
	/// <param name="barcode">The barcode.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the product carrying the barcode; 403 while shopping is off; 404 <c>Retail.Product.NotFound</c>.</returns>
	[HttpGet("products")]
	[EndpointName("findRetailProduct")]
	[EndpointSummary("Find a product by barcode")]
	[ProducesResponseType<ProductView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	public async Task<IActionResult> FindRetailProductAsync([FromQuery, Required] string barcode, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new FindProductQuery(barcode), cancellationToken).ConfigureAwait(false));
	#endregion
}
