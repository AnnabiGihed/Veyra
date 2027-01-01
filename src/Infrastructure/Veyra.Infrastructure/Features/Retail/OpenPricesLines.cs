namespace Veyra.Infrastructure.Features.Retail;

using System.Globalization;
using System.Text.Json;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Translates the lines of the Open Prices files. Contributor fields are never read.
/// </summary>
internal static class OpenPricesLines
{
	#region Constants
	/// <summary>
	/// The country code of the only shops that are read.
	/// </summary>
	private const string Country = "BE";

	/// <summary>
	/// The prefix that marks a store or price key as coming from Open Prices.
	/// </summary>
	private const string KeyPrefix = "openprices:";
	#endregion

	#region Fields
	/// <summary>
	/// The time zone in which the date of an observed price is read.
	/// </summary>
	private static readonly TimeZoneInfo Brussels = TimeZoneInfo.FindSystemTimeZoneById("Europe/Brussels");
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads a Belgian store of a wanted chain.
	/// </summary>
	/// <param name="line">The location line.</param>
	/// <param name="chainNames">The wanted chains.</param>
	/// <returns>The identifier and the store, or nothing when the line is not wanted.</returns>
	public static (string Id, SourceStore Store)? Location(JsonElement line, IReadOnlyList<string> chainNames)
	{
		var id = line.TextOf("id");
		var name = line.TextOf("osm_name");
		var brand = line.TextOf("osm_brand") ?? name;
		var latitude = line.DoubleOf("osm_lat");
		var longitude = line.DoubleOf("osm_lon");
		if (id is null || brand is null || latitude is null || longitude is null
			|| !string.Equals(line.TextOf("osm_address_country_code"), Country, StringComparison.OrdinalIgnoreCase)
			|| !chainNames.Any(chain => brand.StartsWith(chain, StringComparison.OrdinalIgnoreCase)))
		{
			return null;
		}

		var address = $"{line.TextOf("osm_address_postcode")} {line.TextOf("osm_address_city")}".Trim();
		var former = KeyPrefix + id;
		var (key, formerKey) = MapKey(line) is { } mapKey ? (mapKey, former) : (former, null);
		return (id, new SourceStore(key, formerKey, brand, name ?? brand, address, latitude.Value, longitude.Value));
	}

	/// <summary>
	/// Reads a shelf price of a product in a wanted store.
	/// </summary>
	/// <param name="line">The price line.</param>
	/// <param name="stores">The wanted stores by location identifier.</param>
	/// <returns>The price, or nothing when the line is not wanted.</returns>
	public static SourcePrice? Price(JsonElement line, IReadOnlyDictionary<string, SourceStore> stores)
	{
		var id = line.TextOf("id");
		var barcode = line.TextOf("product_code");
		var amount = ShelfAmount(line);
		var location = line.TextOf("location_id");
		if (id is null || barcode is null || amount is null || location is null || !IsWanted(line)
			|| !stores.TryGetValue(location, out var store)
			|| !DateOnly.TryParseExact(line.TextOf("date"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
		{
			return null;
		}

		var midnight = TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(TimeOnly.MinValue), Brussels);
		return new SourcePrice(
			id,
			barcode,
			store,
			SalesChannel.Shelf,
			amount.Value,
			QuarantineRules.Euro,
			new DateTimeOffset(midnight, TimeSpan.Zero),
			null,
			line.TextOf("proof_id"));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the key of a location on OpenStreetMap, which the shipped stores carry too, so that prices reach them.
	/// </summary>
	/// <param name="line">The location line.</param>
	/// <returns>The key, or nothing when the line does not name the element.</returns>
	private static string? MapKey(JsonElement line) =>
		line.TextOf("osm_type") is { } type && line.TextOf("osm_id") is { } element ? Store.MapKey(type, element) : null;

	/// <summary>
	/// Checks the kind, the currency and that the line repeats no other.
	/// </summary>
	/// <param name="line">The price line.</param>
	/// <returns><see langword="true"/> for an original price of one product in euro.</returns>
	private static bool IsWanted(JsonElement line)
	{
		var per = line.TextOf("price_per");
		return string.Equals(line.TextOf("type"), "PRODUCT", StringComparison.Ordinal)
			&& string.Equals(line.TextOf("currency"), QuarantineRules.Euro, StringComparison.Ordinal)
			&& line.TextOf("duplicate_of") is null
			&& (per is null || string.Equals(per, "UNIT", StringComparison.Ordinal));
	}

	/// <summary>
	/// Gives the regular price; the conditions of a discount are not published, so a reduced price is not used.
	/// </summary>
	/// <param name="line">The price line.</param>
	/// <returns>The regular price, or nothing.</returns>
	private static decimal? ShelfAmount(JsonElement line) =>
		line.IsTrue("price_is_discounted") ? line.DecimalOf("price_without_discount") : line.DecimalOf("price");
	#endregion
}
