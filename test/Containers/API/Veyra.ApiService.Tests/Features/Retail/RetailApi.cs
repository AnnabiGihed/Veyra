namespace Veyra.ApiService.Tests.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Builds the bodies of retail requests.
/// </summary>
internal static class RetailApi
{
	#region Public Methods
	/// <summary>
	/// Builds a Colruyt store.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="latitude">The latitude.</param>
	/// <param name="longitude">The longitude.</param>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <returns>The body.</returns>
	public static object Store(string name, double latitude, double longitude, int? expectedVersion = null) => new
	{
		chainId = Domain.Features.Retail.Chain.ColruytId.Value,
		name,
		address = "1000 Brussels",
		latitude,
		longitude,
		isVerified = true,
		expectedVersion,
	};

	/// <summary>
	/// Builds a product of 500 units.
	/// </summary>
	/// <param name="barcode">The barcode.</param>
	/// <param name="ingredientId">The ingredient it supplies.</param>
	/// <param name="unit">The unit of the content.</param>
	/// <returns>The body.</returns>
	public static object Product(string barcode, Guid? ingredientId, string unit) =>
		new { name = "Test pack", barcode, packQuantity = 500, packUnit = unit, ingredientId, aisle = "Other", source = "Test" };

	/// <summary>
	/// Builds a shelf price seen an hour ago.
	/// </summary>
	/// <param name="barcode">The barcode.</param>
	/// <param name="storeId">The store of a store price.</param>
	/// <param name="priceZone">The zone of a zone price.</param>
	/// <param name="priceEur">The price.</param>
	/// <returns>The body.</returns>
	public static object Price(string barcode, Guid? storeId, string? priceZone, decimal priceEur) =>
		new { barcode, storeId, priceZone, chainId = priceZone is null ? (Guid?)null : Domain.Features.Retail.Chain.ColruytId.Value, channel = "Shelf", priceEur, observedAtUtc = DateTimeOffset.UtcNow.AddHours(-1) };
	#endregion
}
