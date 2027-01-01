namespace Veyra.Infrastructure.Tests.Features.Retail;

using Microsoft.Extensions.Options;
using System.IO.Compression;
using System.Net;
using System.Text;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Infrastructure.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the reading of the Open Prices files from hand-made samples; no network is used.
/// </summary>
public sealed class OpenPricesSourceTests
{
	#region Constants
	/// <summary>
	/// A store of a chain, a French one, an unknown shop and a broken line.
	/// </summary>
	private const string Locations = """
		{"id":10,"osm_name":"Colruyt Centre","osm_brand":"Colruyt","osm_address_postcode":"1000","osm_address_city":"Brussels","osm_address_country_code":"BE","osm_lat":"50.85","osm_lon":4.35}
		{"id":11,"osm_name":"Carrefour Lyon","osm_brand":"Carrefour","osm_address_country_code":"FR","osm_lat":45.7,"osm_lon":4.8}
		{"id":12,"osm_name":"Corner shop","osm_address_country_code":"BE","osm_lat":50.8,"osm_lon":4.3}
		not json
		""";

	/// <summary>
	/// Two usable prices among lines that must be skipped.
	/// </summary>
	private const string Prices = """
		{"id":1,"type":"PRODUCT","product_code":"5400000000001","price":"2.49","currency":"EUR","date":"2027-01-10","location_id":10,"owner":"someone"}
		{"id":2,"type":"PRODUCT","product_code":"5400000000002","price":2.0,"price_is_discounted":true,"price_without_discount":3.0,"currency":"EUR","date":"2027-01-10","location_id":10}
		{"id":3,"type":"PRODUCT","product_code":"5400000000003","price":2.0,"price_is_discounted":true,"currency":"EUR","date":"2027-01-10","location_id":10}
		{"id":4,"type":"CATEGORY","price":2.0,"currency":"EUR","date":"2027-01-10","location_id":10}
		{"id":5,"type":"PRODUCT","product_code":"5400000000005","price":2.0,"currency":"GBP","date":"2027-01-10","location_id":10}
		{"id":6,"type":"PRODUCT","product_code":"5400000000006","price":2.0,"currency":"EUR","date":"2027-01-10","location_id":11}
		{"id":7,"type":"PRODUCT","product_code":"5400000000007","price":2.0,"currency":"EUR","date":"2027-01-10","location_id":10,"duplicate_of":1}
		""";
	#endregion

	#region Tests
	/// <summary>
	/// Only regular euro prices of products in Belgian stores of known chains are read.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ReadAsync_SampleFiles_KeepsWantedPrices()
	{
		var prices = await ReadAsync(Locations, Prices);

		Assert.Equal(["1", "2"], prices.Select(price => price.SourceKey), StringComparer.Ordinal);
		var first = prices[0];
		Assert.Equal(("openprices:10", "Colruyt", "1000 Brussels"), (first.Store.ExternalKey, first.Store.Brand, first.Store.Address));
		Assert.Equal((2.49m, new DateTimeOffset(2027, 1, 9, 23, 0, 0, TimeSpan.Zero)), (first.PriceEur, first.ObservedAtUtc));
		Assert.Equal(3.00m, prices[1].PriceEur);
	}

	/// <summary>
	/// A store that names its element on OpenStreetMap is keyed by it, like the shipped shops, and keeps its old key.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ReadAsync_StoreWithMapElement_IsKeyedByIt()
	{
		var prices = await ReadAsync(Locations.Replace("\"id\":10,", "\"id\":10,\"osm_id\":77,\"osm_type\":\"WAY\",", StringComparison.Ordinal), Prices);

		Assert.Equal(("osm:way/77", "openprices:10"), (prices[0].Store.ExternalKey, prices[0].Store.FormerKey));
	}

	/// <summary>
	/// A missing file is reported as an unreachable source.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ReadAsync_FileMissing_Throws()
	{
		await Assert.ThrowsAsync<HttpRequestException>(() => ReadAsync(null, null));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the source over the given file contents.
	/// </summary>
	/// <param name="locations">The store lines, or nothing for a missing file.</param>
	/// <param name="prices">The price lines.</param>
	/// <returns>The prices.</returns>
	private static async Task<List<SourcePrice>> ReadAsync(string? locations, string? prices)
	{
		using var handler = new FakeHandler(request =>
		{
			var text = request.RequestUri?.AbsolutePath.EndsWith("locations.jsonl.gz", StringComparison.Ordinal) == true ? locations : prices;
			return text is null
				? new HttpResponseMessage(HttpStatusCode.NotFound)
				: new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(Zip(text)) };
		});
		using var client = new HttpClient(handler);
		var source = new OpenPricesSource(client, Options.Create(new OpenPricesOptions { IsEnabled = true }));
		List<SourcePrice> read = [];
		await foreach (var price in source.ReadAsync(OpenPricesSource.Belgium, ["Colruyt", "Carrefour"], CancellationToken.None).ConfigureAwait(false))
		{
			read.Add(price);
		}

		return read;
	}

	/// <summary>
	/// Compresses a text.
	/// </summary>
	/// <param name="text">The text.</param>
	/// <returns>The compressed bytes.</returns>
	private static byte[] Zip(string text)
	{
		using var target = new MemoryStream();
		using (var zip = new GZipStream(target, CompressionMode.Compress))
		{
			zip.Write(Encoding.UTF8.GetBytes(text));
		}

		return target.ToArray();
	}
	#endregion
}
