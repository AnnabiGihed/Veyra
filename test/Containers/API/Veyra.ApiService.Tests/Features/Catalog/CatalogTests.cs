namespace Veyra.ApiService.Tests.Features.Catalog;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.Browse;
using Veyra.Application.Features.FoodTracking.Search;
using Veyra.Application.Features.Operations.ListAudit;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies staff maintenance, access rules and custom food.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class CatalogTests(PostgresServer server)
{
	#region Static Instances
	/// <summary>
	/// The meals of the test recipe.
	/// </summary>
	private static readonly string[] SnackOnly = ["Snack"];

	/// <summary>
	/// The equipment of the test recipe.
	/// </summary>
	private static readonly string[] HobOnly = ["Hob"];

	/// <summary>
	/// The allergen of the test flour.
	/// </summary>
	private static readonly string[] GlutenOnly = ["Gluten"];
	#endregion

	#region Access Tests
	/// <summary>
	/// A person without the staff role is refused on every staff route.
	/// </summary>
	/// <param name="method">The method.</param>
	/// <param name="path">The path.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("GET", "ingredients")]
	[InlineData("POST", "ingredients")]
	[InlineData("GET", "ingredients/{id}")]
	[InlineData("PUT", "ingredients/{id}")]
	[InlineData("POST", "ingredients/{id}/publish")]
	[InlineData("POST", "ingredients/{id}/withdraw")]
	[InlineData("GET", "foods")]
	[InlineData("POST", "foods")]
	[InlineData("GET", "foods/{id}")]
	[InlineData("PUT", "foods/{id}")]
	[InlineData("POST", "foods/{id}/publish")]
	[InlineData("POST", "foods/{id}/withdraw")]
	[InlineData("GET", "recipes")]
	[InlineData("POST", "recipes")]
	[InlineData("GET", "recipes/{id}")]
	[InlineData("PUT", "recipes/{id}")]
	[InlineData("POST", "recipes/{id}/publish")]
	[InlineData("POST", "recipes/{id}/withdraw")]
	[InlineData("GET", "audit")]
	public async Task StaffRoute_Person_IsForbidden(string method, string path)
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var route = string.Equals(path, "audit", StringComparison.Ordinal) ? "admin/audit" : "admin/catalog/" + path.Replace("{id}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal);

		using var response = await client.SendAsync(new HttpMethod(method), route, string.Equals(method, "POST", StringComparison.Ordinal) || string.Equals(method, "PUT", StringComparison.Ordinal) ? CatalogApi.Food("Nope") : null);

		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}
	#endregion

	#region Staff Tests
	/// <summary>
	/// The development catalogue holds sample recipes with computed allergens.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task BrowseRecipes_Development_ShowsSampleRecipes()
	{
		using var client = await server.Api.CreateSignedInClientAsync();

		var page = await client.GetAsync<PageResult<RecipeSummaryView>>("recipes?search=porridge");
		var recipe = await client.GetAsync<RecipeView>($"recipes/{page.Items[0].Id}");

		Assert.Contains(Allergen.Milk, recipe.Allergens);
		Assert.True(recipe.PerServing.Kcal > 0);
		Assert.NotEmpty(recipe.Steps);
	}

	/// <summary>
	/// A draft is hidden, publishing shows it, and every staff change is audited.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SaveFood_Staff_PublishesAndAudits()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var person = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");
		var barcode = CatalogApi.Barcode();
		var draft = await staff.PostAsync<FoodRecordView>("admin/catalog/foods", CatalogApi.Food("Audit crackers", barcode));
		await person.AssertFailsAsync(HttpStatusCode.NotFound, "Catalog.Food.NotFound", HttpMethod.Get, $"tracking/foods/barcodes/{barcode}");

		using var published = await staff.SendAsync(HttpMethod.Post, $"admin/catalog/foods/{draft.Id}/publish");

		Assert.Equal(HttpStatusCode.NoContent, published.StatusCode);
		var found = await person.GetAsync<FoodItemView>($"tracking/foods/barcodes/{barcode}");
		Assert.Equal((draft.Id, false), (found.Id, found.IsCustom));
		var audit = await staff.GetAsync<PageResult<AuditEntryView>>("admin/audit?pageSize=100");
		Assert.Contains(audit.Items, entry => entry.SubjectId == draft.Id && string.Equals(entry.Action, "catalog.food.create", StringComparison.Ordinal));
		Assert.Contains(audit.Items, entry => entry.SubjectId == draft.Id && string.Equals(entry.Action, "catalog.food.publish", StringComparison.Ordinal));
		await staff.AssertFailsAsync(HttpStatusCode.Conflict, "Catalog.Barcode.Taken", HttpMethod.Post, "admin/catalog/foods", CatalogApi.Food("Twin", barcode));
		await staff.AssertFailsAsync(HttpStatusCode.Conflict, "Catalog.Entry.VersionMismatch", HttpMethod.Put, $"admin/catalog/foods/{draft.Id}", CatalogApi.Food("Late", barcode, expectedVersion: 1));
	}

	/// <summary>
	/// A recipe with a draft ingredient cannot be published.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task PublishRecipe_DraftIngredient_Conflicts()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		var ingredient = await staff.PostAsync<IngredientRecordView>("admin/catalog/ingredients", new
		{
			details = new
			{
				name = new { en = "Draft flour" },
				nutrients = new { kcal = 340 },
				allergens = GlutenOnly,
				dietTags = Array.Empty<string>(),
				tags = Array.Empty<string>(),
				groups = Array.Empty<string>(),
				unit = "Gram",
				aisle = "Pantry",
				isPantryStaple = true,
			},
		});
		var recipe = await staff.PostAsync<RecipeRecordView>("admin/catalog/recipes", Recipe("Flat bread", ingredient.Id));

		await staff.AssertFailsAsync(HttpStatusCode.Conflict, "Catalog.Recipe.IngredientUnpublished", HttpMethod.Post, $"admin/catalog/recipes/{recipe.Id}/publish");
		await staff.AssertFailsAsync(HttpStatusCode.BadRequest, "Catalog.Source.Required", HttpMethod.Post, $"admin/catalog/ingredients/{ingredient.Id}/publish");
	}
	#endregion

	#region Custom Food Tests
	/// <summary>
	/// A custom food is only visible to its owner, is exported and can be deleted by nobody else.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task CustomFood_OtherPerson_CannotSeeIt()
	{
		using var owner = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");
		using var other = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");
		var barcode = CatalogApi.Barcode();
		var food = await owner.PostAsync<FoodRecordView>("me/custom-foods", CatalogApi.Food("Grandmother biscuit", barcode));

		var mine = await owner.GetAsync<FoodSearchView>("tracking/foods/search?term=grandmother");
		var theirs = await other.GetAsync<FoodSearchView>("tracking/foods/search?term=grandmother");

		Assert.Contains(mine.Foods.Items, item => item.Id == food.Id && item.IsCustom);
		Assert.DoesNotContain(theirs.Foods.Items, item => item.Id == food.Id);
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Catalog.Food.NotFound", HttpMethod.Get, $"tracking/foods/barcodes/{barcode}");
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Catalog.Food.NotFound", HttpMethod.Delete, $"me/custom-foods/{food.Id}");
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Catalog.Food.NotFound", HttpMethod.Put, $"me/custom-foods/{food.Id}", CatalogApi.Food("Taken over", expectedVersion: food.Version));
		var listed = await owner.GetAsync<PageResult<FoodRecordView>>("me/custom-foods");
		Assert.Contains(listed.Items, item => item.Id == food.Id);
		Assert.Empty((await other.GetAsync<PageResult<FoodRecordView>>("me/custom-foods")).Items);
		await owner.AssertFailsAsync(HttpStatusCode.NotFound, "Catalog.Lookup.NotFound", HttpMethod.Get, $"me/custom-foods/prefill?barcode={barcode}");
		var export = await owner.GetAsync<AccountExport>("account/export");
		Assert.Contains("Grandmother biscuit", JsonSerializer.Serialize(export, ApiClient.Json), StringComparison.Ordinal);

		using var deleted = await owner.SendAsync(HttpMethod.Delete, $"me/custom-foods/{food.Id}");

		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
	}

	/// <summary>
	/// A custom recipe is usable by its owner at once and hidden from others, and needs the feature.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task CustomRecipe_Owner_SeesItAlone()
	{
		using var owner = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");
		using var other = await server.Api.CreateSignedInClientAsync();
		var rice = (await owner.GetAsync<PageResult<IngredientSummaryView>>("ingredients?search=rice")).Items.First(item => string.Equals(item.Name, "Rice", StringComparison.Ordinal));

		var recipe = await owner.PostAsync<RecipeRecordView>("me/custom-recipes", Recipe("Family rice", rice.Id));

		var view = await owner.GetAsync<RecipeView>($"recipes/{recipe.Id}");
		Assert.True(view.IsCustom);
		var listed = await owner.GetAsync<PageResult<RecipeRecordView>>("me/custom-recipes");
		Assert.Contains(listed.Items, item => item.Id == recipe.Id);
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Catalog.Recipe.NotFound", HttpMethod.Get, $"recipes/{recipe.Id}");
		await other.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, "me/custom-recipes", Recipe("No", rice.Id));
		await other.EnableAsync("FoodTracking");
		Assert.Empty((await other.GetAsync<PageResult<RecipeRecordView>>("me/custom-recipes")).Items);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the body of a one-line recipe.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="ingredientId">The ingredient.</param>
	/// <returns>The body.</returns>
	private static object Recipe(string name, Guid ingredientId) => new
	{
		content = new
		{
			name = new { en = name },
			cuisine = "Other",
			servings = 2,
			mealKinds = SnackOnly,
			lines = new[] { new { ingredientId, quantity = 100, unit = "Gram", isOptional = false, substituteIds = Array.Empty<Guid>() } },
			steps = new[] { new { text = new { en = "Cook." }, minutes = 10, isActive = true } },
			equipment = HobOnly,
			prepMinutes = 5,
			activeCookMinutes = 10,
			passiveCookMinutes = 0,
			cleaningMinutes = 5,
			storageRules = Array.Empty<object>(),
		},
	};
	#endregion
}
