namespace Veyra.Infrastructure.Tests.Features.Catalog;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Pivot.Framework.Domain.Shared;
using System.Net;
using System.Text;
using Veyra.Domain.Features.Catalog;
using Veyra.Infrastructure.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the barcode lookup from hand-made samples; no network is used.
/// </summary>
public sealed class OpenFoodFactsLookupTests
{
	#region Constants
	/// <summary>
	/// A product with every value.
	/// </summary>
	private const string Complete = """
		{"product":{"product_name":"Oat biscuit","brands":"Acme,Other","serving_quantity":"40","allergens_tags":["en:gluten","en:unknown"],
		"nutriments":{"energy-kcal_100g":450,"proteins_100g":8,"carbohydrates_100g":60,"sugars_100g":20,"fat_100g":18,"saturated-fat_100g":6,"fiber_100g":5,"salt_100g":0.5}}}
		""";
	#endregion

	#region Tests
	/// <summary>
	/// A complete product becomes a food with its source.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task FindAsync_CompleteProduct_GivesTheFood()
	{
		var found = await FindAsync(Complete, true);

		Assert.True(found.IsSuccess);
		Assert.Equal(("Oat biscuit", "Acme", 40m), (found.Value.Name.En, found.Value.Brand, found.Value.ServingSize));
		Assert.Equal([Allergen.Gluten], found.Value.Allergens);
		Assert.Equal("ODbL", found.Value.Source?.License);
	}

	/// <summary>
	/// A missing nutrient is never filled in.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task FindAsync_PartialProduct_IsNotFound()
	{
		var found = await FindAsync("""{"product":{"product_name":"Oat","nutriments":{"energy-kcal_100g":400}}}""", true);

		Assert.Equal(CatalogErrors.LookupNotFound, found.Error);
	}

	/// <summary>
	/// A switched-off lookup makes no call.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task FindAsync_SwitchedOff_IsNotFound()
	{
		var found = await FindAsync(null, false);

		Assert.Equal(CatalogErrors.LookupNotFound, found.Error);
	}

	/// <summary>
	/// A failing database is reported as unavailable.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task FindAsync_ServerError_IsUnavailable()
	{
		var found = await FindAsync(null, true);

		Assert.Equal(CatalogErrors.LookupUnavailable, found.Error);
	}

	/// <summary>
	/// A garbled answer is reported as unavailable.
	/// </summary>
	/// <param name="answer">The body.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("{\"product\":")]
	[InlineData("<html>Busy</html>")]
	public async Task FindAsync_MalformedAnswer_IsUnavailable(string answer)
	{
		var found = await FindAsync(answer, true);

		Assert.Equal(CatalogErrors.LookupUnavailable, found.Error);
	}

	/// <summary>
	/// A time-out of the client is reported as unavailable.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task FindAsync_TimeOut_IsUnavailable()
	{
		using var handler = new FakeHandler(_ => throw new TaskCanceledException("Too slow.", new TimeoutException()));
		using var client = new HttpClient(handler);

		var found = await Lookup(client, true).FindAsync("5400000000001", CancellationToken.None);

		Assert.Equal(CatalogErrors.LookupUnavailable, found.Error);
	}

	/// <summary>
	/// The caller's own cancellation is not turned into an answer.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task FindAsync_CallerCancels_Propagates()
	{
		using var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
		using var client = new HttpClient(handler);
		using var cancelled = new CancellationTokenSource();
		await cancelled.CancelAsync();

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Lookup(client, true).FindAsync("5400000000001", cancelled.Token));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the lookup over a client.
	/// </summary>
	/// <param name="client">The client.</param>
	/// <param name="isEnabled">Whether lookups are on.</param>
	/// <returns>The lookup.</returns>
	private static OpenFoodFactsLookup Lookup(HttpClient client, bool isEnabled) =>
		new(client, Options.Create(new OpenFoodFactsOptions { IsEnabled = isEnabled }), TimeProvider.System, NullLogger<OpenFoodFactsLookup>.Instance);

	/// <summary>
	/// Looks a barcode up against a fixed answer.
	/// </summary>
	/// <param name="answer">The body, or nothing for a server error.</param>
	/// <param name="isEnabled">Whether lookups are on.</param>
	/// <returns>The result.</returns>
	private static async Task<Result<FoodDetails>> FindAsync(string? answer, bool isEnabled)
	{
		using var handler = new FakeHandler(_ => answer is null
			? new HttpResponseMessage(HttpStatusCode.InternalServerError)
			: new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(answer, Encoding.UTF8, "application/json") });
		using var client = new HttpClient(handler);
		return await Lookup(client, isEnabled).FindAsync("5400000000001", CancellationToken.None).ConfigureAwait(false);
	}
	#endregion
}
