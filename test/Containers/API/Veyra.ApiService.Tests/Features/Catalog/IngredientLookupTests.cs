namespace Veyra.ApiService.Tests.Features.Catalog;

using System.Net;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Catalog.Browse;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies reading published ingredients by identifier against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class IngredientLookupTests(PostgresServer server)
{
	#region Lookup Tests
	/// <summary>
	/// Verifies localized names, that unknown and draft ingredients are left out, and the limits of a request.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ById_ReturnsPublishedIngredientsOnly()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		using var anonymous = server.Api.CreateAnonymousClient();
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		var rice = (await client.GetAsync<PageResult<IngredientSummaryView>>("ingredients?search=rice")).Items[0];
		var draft = await staff.PostAsync<Application.Features.Catalog.IngredientRecordView>("admin/catalog/ingredients", new
		{
			details = new
			{
				name = new { en = "Draft lookup flour" },
				nutrients = new { kcal = 340 },
				allergens = Array.Empty<string>(),
				dietTags = Array.Empty<string>(),
				tags = Array.Empty<string>(),
				groups = Array.Empty<string>(),
				unit = "Gram",
				aisle = "Pantry",
				isPantryStaple = true,
			},
		});

		var found = await client.GetAsync<List<IngredientSummaryView>>($"ingredients/by-id?id={rice.Id}&id={draft.Id}&id={Guid.CreateVersion7()}&id={rice.Id}");

		Assert.Equal((rice.Id, rice.Name), (Assert.Single(found).Id, found[0].Name));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "ingredients/by-id");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "ingredients/by-id?id=rice");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, $"ingredients/by-id?{string.Join('&', Enumerable.Range(0, 101).Select(_ => $"id={Guid.CreateVersion7()}"))}");
		await anonymous.AssertFailsAsync(HttpStatusCode.Unauthorized, null, HttpMethod.Get, $"ingredients/by-id?id={rice.Id}");
	}
	#endregion
}
