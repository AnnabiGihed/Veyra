namespace Veyra.ApiService.Tests.Features.Pantry;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Pantry;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the pantry and its privacy.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class PantryTests(PostgresServer server)
{
	#region Tests
	/// <summary>
	/// The pantry is closed until the feature is on.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Pantry_FeatureOff_Returns403()
	{
		using var client = await server.Api.CreateSignedInClientAsync();

		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "pantry/items");
	}

	/// <summary>
	/// An item is added, adjusted, listed, exported and deleted, and no other account reaches it.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Pantry_ItemLifeCycle_IsPrivate()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Pantry");
		using var other = await CatalogApi.CreatePersonAsync(server.Api, "Pantry");

		var item = await client.PostAsync<PantryItemView>("pantry/items", Item("Grandmother jam", 500, null));
		var adjusted = await client.PostAsync<PantryItemView>($"pantry/items/{item.Id}/adjustments", new { delta = -100, reason = "Used" });

		Assert.Equal(400, adjusted.Quantity);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Pantry.Item.NotEnoughStock", HttpMethod.Post, $"pantry/items/{item.Id}/adjustments", new { delta = -900, reason = "Used" });
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Pantry.Item.VersionMismatch", HttpMethod.Put, $"pantry/items/{item.Id}", Item("Jam", 1, item.Version));
		var replaced = await client.SendAsync<PantryItemView>(HttpMethod.Put, $"pantry/items/{item.Id}", Item("Grandmother jam", 250, adjusted.Version));
		Assert.Equal(250, replaced.Quantity);
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Pantry.Item.NotFound", HttpMethod.Put, $"pantry/items/{item.Id}", Item("Taken", 1, replaced.Version));
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Pantry.Item.NotFound", HttpMethod.Post, $"pantry/items/{item.Id}/adjustments", new { delta = -1, reason = "Used" });
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Pantry.Item.NotFound", HttpMethod.Delete, $"pantry/items/{item.Id}");
		Assert.Empty((await other.GetAsync<PageResult<PantryItemView>>("pantry/items")).Items);
		Assert.Single((await client.GetAsync<PageResult<PantryItemView>>("pantry/items")).Items);
		var export = JsonSerializer.Serialize(await client.GetAsync<AccountExport>("account/export"), ApiClient.Json);
		Assert.Contains("\"pantry\"", export, StringComparison.Ordinal);
		Assert.Contains("Grandmother jam", export, StringComparison.Ordinal);
		using var deleted = await client.SendAsync(HttpMethod.Delete, $"pantry/items/{item.Id}");
		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
	}

	/// <summary>
	/// A body without a mandatory field is a caller error, not a server error.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task AddItem_MandatoryFieldMissing_Returns400()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Pantry");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, "pantry/items", new { name = "Rice", unit = "Gram", storage = "Ambient" });
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the body of an item.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="quantity">The amount in grams.</param>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <returns>The body.</returns>
	private static object Item(string name, decimal quantity, int? expectedVersion) =>
		new { name, quantity, unit = "Gram", storage = "Ambient", expectedVersion };
	#endregion
}
