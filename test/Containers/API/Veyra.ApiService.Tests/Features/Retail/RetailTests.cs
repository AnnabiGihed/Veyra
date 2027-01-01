namespace Veyra.ApiService.Tests.Features.Retail;

using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Retail.SearchStores;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the shared stores, products, sources and prices.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class RetailTests(PostgresServer server)
{
	#region Tests
	/// <summary>
	/// Staff find a store by words of its name or address whatever the case, and read one store by itself.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Administration_Stores_AreSearchedAndReadOneByOne()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		var marker = Guid.NewGuid().ToString("N")[..12];
		var store = await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store($"Colruyt {marker}", 50.7, 4.7));

		var byName = await staff.GetAsync<PageResult<StoreView>>($"admin/retail/stores?search={marker.ToUpperInvariant()}&pageSize=100");
		var none = await staff.GetAsync<PageResult<StoreView>>($"admin/retail/stores?search={marker}%20nowhere&pageSize=100");
		var one = await staff.GetAsync<StoreView>($"admin/retail/stores/{store.Id}");

		Assert.Equal(store.Id, Assert.Single(byName.Items).Id);
		Assert.Equal(1, byName.Total);
		Assert.Empty(none.Items);
		Assert.Equal(store.Details.Name, one.Details.Name);
		await staff.AssertFailsAsync(HttpStatusCode.NotFound, "Retail.Store.NotFound", HttpMethod.Get, $"admin/retail/stores/{Guid.NewGuid()}");
	}

	/// <summary>
	/// Only staff reach the administration.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Administration_PersonWithoutStaffRole_Returns403()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");

		await client.AssertFailsAsync(HttpStatusCode.Forbidden, null, HttpMethod.Get, "admin/retail/stores");
	}

	/// <summary>
	/// Without a position, stores are found by words of their name or address in name order, and a text without a letter
	/// or digit finds nothing.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SearchStores_Text_FindsByNameOrAddress()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		var marker = Guid.NewGuid().ToString("N")[..12];
		var second = await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store($"{marker} B", 50.7, 4.7));
		var first = await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store($"{marker} A", 50.7, 4.7));

		var byName = (await client.GetAsync<StoreSearchView>($"retail/stores?search={marker.ToUpperInvariant()}")).Stores;
		var byAddress = (await client.GetAsync<StoreSearchView>($"retail/stores?search={Uri.EscapeDataString(first.Details.Address)}")).Stores;
		var wildcard = (await client.GetAsync<StoreSearchView>("retail/stores?search=%25%25")).Stores;

		Assert.Equal([first.Id, second.Id], byName.Select(store => store.Id));
		Assert.All(byName, store => Assert.Null(store.DistanceKm));
		Assert.NotEmpty(byAddress);
		Assert.InRange(byAddress.Count, 1, 100);
		Assert.Empty(wildcard);
	}

	/// <summary>
	/// Every typed word must occur in the name or the address, in any order and without regard to accents and hyphens.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SearchStores_WordsInAnyOrder_IgnoresAccentsAndHyphens()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		var marker = Guid.NewGuid().ToString("N")[..12];
		var store = await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store($"Supermarché Sint-Gillis {marker}", 50.7, 4.7));

		var found = (await client.GetAsync<StoreSearchView>($"retail/stores?search=brussels%20sint%20gillis%20supermarche%20{marker}")).Stores;
		var other = (await client.GetAsync<StoreSearchView>($"retail/stores?search=antwerpen%20{marker}")).Stores;

		Assert.Equal(store.Id, Assert.Single(found).Id);
		Assert.Empty(other);
	}

	/// <summary>
	/// Both ways of searching say whether more stores match than the hundred they return.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SearchStores_MoreThanTheLimit_SaysSo()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		var marker = Guid.NewGuid().ToString("N")[..12];
		var byText = $"retail/stores?search={marker}";
		const string ByPosition = "retail/stores?latitude=47.2&longitude=6.2&radiusKm=1";
		for (var index = 0; index < 100; index++)
		{
			await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store($"{marker} {index}", 47.2, 6.2));
		}

		var textAtLimit = await client.GetAsync<JsonElement>(byText);
		var positionAtLimit = await client.GetAsync<JsonElement>(ByPosition);
		await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store($"{marker} more", 47.2, 6.2));
		var textOverLimit = await client.GetAsync<JsonElement>(byText);
		var positionOverLimit = await client.GetAsync<JsonElement>(ByPosition);

		Assert.All(
			[textAtLimit, positionAtLimit, textOverLimit, positionOverLimit],
			answer => Assert.Equal(100, answer.GetProperty("stores").GetArrayLength()));
		Assert.Equal(
			[false, false, true, true],
			new[] { textAtLimit, positionAtLimit, textOverLimit, positionOverLimit }.Select(answer => answer.GetProperty("hasMore").GetBoolean()));
	}

	/// <summary>
	/// Exactly one way of searching is taken: a whole position, with or without a radius, or a text of a usable length
	/// without control characters.
	/// </summary>
	/// <param name="query">The query string.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("")]
	[InlineData("?search=%20a%20")]
	[InlineData("?search=a%01b")]
	[InlineData("?latitude=50.5")]
	[InlineData("?longitude=4.5")]
	[InlineData("?radiusKm=5")]
	[InlineData("?search=Colruyt&radiusKm=5")]
	[InlineData("?search=Colruyt&latitude=50.5")]
	[InlineData("?search=Colruyt&latitude=50.5&longitude=4.5")]
	public async Task SearchStores_NotOneWay_Returns400(string query)
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Retail.Store.SearchInvalid", HttpMethod.Get, $"retail/stores{query}");
	}

	/// <summary>
	/// Stores at the same distance come in the order of their identifiers, so that the same stores are kept at the limit.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SearchStores_SameDistance_OrdersById()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		List<Guid> created = [];
		foreach (var name in new[] { "Tie C", "Tie B", "Tie A" })
		{
			created.Add((await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store(name, 49.6, 5.6))).Id);
		}

		var near = (await client.GetAsync<StoreSearchView>("retail/stores?latitude=49.6&longitude=5.6&radiusKm=1")).Stores;

		Assert.Equal(created.Order(), near.Select(store => store.Id).Where(created.Contains));
	}

	/// <summary>
	/// A text of one character, or longer than any address, is refused.
	/// </summary>
	/// <param name="length">The number of characters.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData(1)]
	[InlineData(StoreDetails.MaximumAddressLength + 1)]
	public async Task SearchStores_TextLengthOutOfRange_Returns400(int length)
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, $"retail/stores?search={new string('a', length)}");
	}

	/// <summary>
	/// A store is found by position and a product by barcode, with the shopping feature.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Search_StoresAndProducts_NeedTheFeature()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var off = await server.Api.CreateSignedInClientAsync();
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		var store = await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store("Colruyt Search", 50.5, 4.5));
		var barcode = CatalogApi.Barcode();
		await staff.PostAsync<ProductView>("admin/retail/products", RetailApi.Product(barcode, null, "Gram"));

		var near = (await client.GetAsync<StoreSearchView>("retail/stores?latitude=50.501&longitude=4.5&radiusKm=2")).Stores;
		var found = await client.GetAsync<ProductView>($"retail/products?barcode={barcode}");

		Assert.Contains(near, item => item.Id == store.Id && item.DistanceKm < 1);
		Assert.Equal(barcode, found.Details.Barcode);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "retail/stores?latitude=50.5&longitude=4.5&radiusKm=90");
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Retail.Product.NotFound", HttpMethod.Get, $"retail/products?barcode={CatalogApi.Barcode()}");
		await off.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, $"retail/products?barcode={barcode}");
		await staff.AssertFailsAsync(HttpStatusCode.Conflict, "Retail.Product.BarcodeTaken", HttpMethod.Post, "admin/retail/products", RetailApi.Product(barcode, null, "Gram"));
		await staff.AssertFailsAsync(HttpStatusCode.Conflict, "Retail.Record.VersionMismatch", HttpMethod.Put, $"admin/retail/stores/{store.Id}", RetailApi.Store("Colruyt Search", 50.5, 4.5, 99));
	}

	/// <summary>
	/// A source starts pending, and a checked price can be corrected once.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SourcesAndPrices_Staff_DecideAndCorrect()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		var sources = await staff.GetAsync<PageResult<SourceView>>("admin/retail/sources");
		var source = sources.Items.Single(item => string.Equals(item.Name, "openprices", StringComparison.Ordinal));
		var decided = await staff.SendAsync<SourceView>(HttpMethod.Put, "admin/retail/sources/openprices", new { rights = "Approved", evidenceReference = "ODbL", termsUrl = "https://opendatacommons.org/licenses/odbl/", expectedVersion = source.Version });
		var barcode = CatalogApi.Barcode();
		await staff.PostAsync<ProductView>("admin/retail/products", RetailApi.Product(barcode, null, "Gram"));
		var price = RetailApi.Price(barcode, null, "test-zone", 2.5m);

		var first = await staff.PostAsync<ObservationView>("admin/retail/observations", price);
		var second = await staff.PostAsync<ObservationView>($"admin/retail/observations/{first.Id}/replacement", RetailApi.Price(barcode, null, "test-zone", 2.4m));

		Assert.False(source.IsEnabled);
		Assert.Equal(RightsStatus.Approved, decided.Rights);
		Assert.NotEqual(first.Id, second.Id);
		var all = await staff.GetAsync<PageResult<ObservationView>>("admin/retail/observations?status=Replaced&pageSize=100");
		Assert.Contains(all.Items, item => item.Id == first.Id && item.ReplacedById == second.Id);
		await staff.AssertFailsAsync(HttpStatusCode.Conflict, "Retail.Price.Replaced", HttpMethod.Post, $"admin/retail/observations/{first.Id}/replacement", price);
		await staff.AssertFailsAsync(HttpStatusCode.NotFound, "Retail.Import.NotFound", HttpMethod.Post, $"admin/retail/imports/{Guid.NewGuid()}/retry");
		Assert.NotNull(await staff.GetAsync<PageResult<ImportRunView>>("admin/retail/imports"));
	}

	/// <summary>
	/// Verifies that a price held back for an unknown barcode is accepted once a product carries it, keeping its times.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SaveProduct_BarcodeAwaited_AcceptsTheHeldPrice()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		var barcode = CatalogApi.Barcode();
		var store = await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store("Colruyt Awaited", 50.6, 4.6));
		var held = ImportedPrice(barcode, new StoreId(store.Id));
		var context = server.CreateContext();
		await using (context)
		{
			context.Add(held);
			await context.SaveChangesAsync();
		}

		await staff.PostAsync<ProductView>("admin/retail/products", RetailApi.Product(barcode, null, "Gram"));

		var after = server.CreateContext();
		await using (after)
		{
			var judged = await after.Set<PriceObservation>().SingleAsync(row => row.Id == held.Id);
			Assert.Equal((ObservationStatus.Accepted, (QuarantineReason?)null), (judged.Status, judged.QuarantineReason));
			Assert.NotNull(judged.ProductId);
			Assert.True(judged.ObservedAtUtc < judged.ImportedAtUtc);
		}
	}

	/// <summary>
	/// Verifies that a zone price needs a chain and that a promotion must be cheaper than the shelf price.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SavePrice_ZoneWithoutChainOrBadPromotion_IsRefused()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		var barcode = CatalogApi.Barcode();
		await staff.PostAsync<ProductView>("admin/retail/products", RetailApi.Product(barcode, null, "Gram"));
		var seen = DateTimeOffset.UtcNow.AddHours(-1);
		var noChain = new { barcode, priceZone = "zone-a", channel = "Shelf", priceEur = 2m, observedAtUtc = seen };
		var promotion = new { priceEur = 3m, endsAtUtc = seen.AddDays(2), minimumQuantity = 1, needsLoyaltyCard = false };
		var dearer = new { barcode, priceZone = "zone-a", chainId = Chain.ColruytId.Value, channel = "Shelf", priceEur = 2m, observedAtUtc = seen, promotion };

		await staff.AssertFailsAsync(HttpStatusCode.BadRequest, "Retail.Price.Invalid", HttpMethod.Post, "admin/retail/observations", noChain);
		await staff.AssertFailsAsync(HttpStatusCode.BadRequest, "Retail.Price.Invalid", HttpMethod.Post, "admin/retail/observations", dearer);
	}

	/// <summary>
	/// Verifies that two corrections of one price cannot both be saved.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Replace_Concurrently_SecondFails()
	{
		var held = ImportedPrice(CatalogApi.Barcode(), null);
		var seed = server.CreateContext();
		await using (seed)
		{
			seed.Add(held);
			await seed.SaveChangesAsync();
		}

		var first = server.CreateContext();
		var second = server.CreateContext();
		await using (first)
		{
			await using (second)
			{
				(await first.Set<PriceObservation>().SingleAsync(row => row.Id == held.Id)).ReplaceWith(PriceObservationId.New());
				(await second.Set<PriceObservation>().SingleAsync(row => row.Id == held.Id)).ReplaceWith(PriceObservationId.New());
				await first.SaveChangesAsync();

				await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
			}
		}
	}

	/// <summary>
	/// Verifies that a retry only queues the import for the jobs host, once.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Retry_FailedRun_QueuesItOnce()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		var failed = ImportRun.Start("openprices", "BE", 1, DateTimeOffset.UtcNow.AddHours(-1));
		failed.Fail(RetailErrors.SourceUnreachable.Code, new ImportCounts(0, 0, 0, 0), DateTimeOffset.UtcNow);
		var context = server.CreateContext();
		await using (context)
		{
			context.Add(failed);
			await context.SaveChangesAsync();
		}

		using var answer = await staff.SendAsync(HttpMethod.Post, $"admin/retail/imports/{failed.Id.Value}/retry");
		var first = JsonSerializer.Deserialize<ImportRunView>(await answer.Content.ReadAsStringAsync(), ApiClient.Json);
		using var again = await staff.SendAsync(HttpMethod.Post, $"admin/retail/imports/{failed.Id.Value}/retry");
		var second = JsonSerializer.Deserialize<ImportRunView>(await again.Content.ReadAsStringAsync(), ApiClient.Json);

		Assert.Equal((HttpStatusCode.Accepted, HttpStatusCode.Accepted), (answer.StatusCode, again.StatusCode));
		Assert.Equal((ImportState.Pending, first?.Id), (second?.State, second?.Id));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds an imported price that waits for a product to carry its barcode.
	/// </summary>
	/// <param name="barcode">The barcode.</param>
	/// <param name="storeId">The store.</param>
	/// <returns>The observation.</returns>
	private static PriceObservation ImportedPrice(string barcode, StoreId? storeId)
	{
		var now = DateTimeOffset.UtcNow;
		var facts = new PriceFacts(barcode, null, storeId, null, SalesChannel.Shelf, 2m, QuarantineRules.Euro, now.AddDays(-1), null, "test", Guid.NewGuid().ToString("N"), null, null);
		return PriceObservation.Record(facts, QuarantineReason.UnknownBarcode, now);
	}
	#endregion
}
