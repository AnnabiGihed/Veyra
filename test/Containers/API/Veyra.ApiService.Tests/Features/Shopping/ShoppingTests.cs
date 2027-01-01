namespace Veyra.ApiService.Tests.Features.Shopping;

using System.Globalization;
using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Features.Retail;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.Browse;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Pantry;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Application.Features.Shopping;
using Veyra.Application.Features.Shopping.Preferences;
using Veyra.Application.Features.Shopping.Skip;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Retail;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies shopping lists, comparison, trips and preferences.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class ShoppingTests(PostgresServer server)
{
	#region Static Instances
	/// <summary>
	/// The equipment of the test kitchen.
	/// </summary>
	private static readonly string[] Kitchen = ["Oven", "Hob", "Microwave", "Blender"];

	/// <summary>
	/// The meal kinds the preferences ask to plan.
	/// </summary>
	private static readonly string[] Meals = ["Breakfast", "Lunch", "Dinner"];
	#endregion

	#region Tests
	/// <summary>
	/// A list follows the planned meals and the pantry, keeps check-offs when computed again, and fills the pantry.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ShoppingList_PlannedWeek_UsesThePantryAndKeepsChecks()
	{
		using var client = await CreateShopperAsync();
		using var other = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var line = list.Lines.First(candidate => candidate.ToBuy > 0);
		await client.PostAsync<PantryItemView>("pantry/items", new { ingredientId = line.IngredientId, quantity = line.Needed * 2, unit = line.Unit, storage = "Ambient" });
		var stocked = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/regeneration", new { expectedVersion = list.Version });
		var covered = stocked.Lines.Single(candidate => candidate.StableId == line.StableId);
		Assert.Equal((line.Needed, 0m), (covered.FromStock, covered.ToBuy));

		var wanted = stocked.Lines.First(candidate => candidate.ToBuy > 0);
		var path = $"shopping/lists/{list.Id}/lines/{wanted.StableId}/check";
		var check = new { isChecked = true, actualPriceEur = 1.25, ingredientId = wanted.IngredientId, quantity = wanted.ToBuy, packs = wanted.Packs, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
		var checkedOff = await client.PostAsync<ShoppingListView>(path, check);
		var again = await client.PostAsync<ShoppingListView>(path, check);
		var computed = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/regeneration", new { expectedVersion = again.Version });

		Assert.Equal(checkedOff.Version, again.Version);
		Assert.True(computed.Lines.Single(candidate => candidate.StableId == wanted.StableId).IsChecked);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Shopping.List.AlreadyOpen", HttpMethod.Post, "shopping/lists", Window());
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Shopping.List.VersionMismatch", HttpMethod.Post, $"shopping/lists/{list.Id}/regeneration", new { expectedVersion = list.Version });
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Shopping.List.NotFound", HttpMethod.Post, path, check);
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Shopping.List.NotFound", HttpMethod.Get, "shopping/lists/current");
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Shopping.List.NotFound", HttpMethod.Get, $"shopping/lists/{list.Id}/trip");

		var added = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/lines", new { name = "Candles", quantity = 2, unit = "Piece" });
		var own = added.Lines.Single(candidate => candidate.IsManual);
		using var removed = await client.SendAsync(HttpMethod.Delete, $"shopping/lists/{list.Id}/lines/{own.StableId}");
		Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
		var current = await client.GetAsync<ShoppingListView>("shopping/lists/current");
		var done = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/completion", new { expectedVersion = current.Version, actualTotalEur = 12.5, addToPantry = true });

		Assert.Equal(ShoppingListStatus.Done, done.Status);
		var pantry = await client.GetAsync<PageResult<PantryItemView>>("pantry/items?pageSize=100");
		Assert.Contains(pantry.Items, item => item.IngredientId == wanted.IngredientId);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Shopping.List.Closed", HttpMethod.Post, $"shopping/lists/{list.Id}/skip", new { expectedVersion = done.Version });
		var export = JsonSerializer.Serialize(await client.GetAsync<AccountExport>("account/export"), ApiClient.Json);
		Assert.Contains("\"shopping\"", export, StringComparison.Ordinal);
	}

	/// <summary>
	/// A skipped trip proposes meals from the pantry without changing the plan.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Skip_PlannedWeek_ProposesWithoutApplying()
	{
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var before = await client.GetAsync<MealPlanView>($"meals/plans/{Format(Monday())}");

		var skipped = await client.PostAsync<SkippedTripView>($"shopping/lists/{list.Id}/skip", new { expectedVersion = list.Version });

		Assert.Equal(ShoppingListStatus.Skipped, skipped.List.Status);
		Assert.NotEmpty(skipped.FallbackMeals);
		Assert.Equal(before.Revision, (await client.GetAsync<MealPlanView>($"meals/plans/{Format(Monday())}")).Revision);
	}

	/// <summary>
	/// Preferred stores are compared and a trip is suggested.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Comparison_PreferredStore_QuotesKnownPrices()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var line = list.Lines.First(candidate => candidate.ToBuy > 0);
		var store = await staff.PostAsync<StoreView>("admin/retail/stores", RetailApi.Store("Colruyt Compare", 51.2, 4.4));
		var barcode = CatalogApi.Barcode();
		await staff.PostAsync<ProductView>("admin/retail/products", RetailApi.Product(barcode, line.IngredientId, line.Unit.ToString()));
		await staff.PostAsync<ObservationView>("admin/retail/observations", RetailApi.Price(barcode, store.Id, null, 1.99m));
		await client.SendAsync<ShoppingPreferencesView>(HttpMethod.Put, "shopping/preferences", Preferences([store.Id], false, 0));

		var comparison = await client.GetAsync<BasketComparison>($"shopping/lists/{list.Id}/comparison?channel=Shelf");
		var trip = await client.GetAsync<TripSuggestion>($"shopping/lists/{list.Id}/trip");

		var quote = Assert.Single(comparison.Quotes);
		Assert.Contains(quote.Lines, quoted => quoted.LineId == line.StableId);
		Assert.NotNull(trip.Trip);
	}

	/// <summary>
	/// Choices are versioned, and the location reminder needs its own feature.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Preferences_VersionAndFeatures_AreChecked()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");

		var initial = await client.GetAsync<ShoppingPreferencesView>("shopping/preferences");
		await client.SendAsync<ShoppingPreferencesView>(HttpMethod.Put, "shopping/preferences", Preferences([], false, initial.Version));

		await client.AssertFailsAsync(HttpStatusCode.Conflict, null, HttpMethod.Put, "shopping/preferences", Preferences([], false, initial.Version));
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Put, "shopping/preferences", Preferences([], true, 1));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Put, "shopping/preferences", new { expectedVersion = 1 });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.List.WindowInvalid", HttpMethod.Post, "shopping/lists", new { from = "2020-01-01", to = "2020-01-02" });
	}

	/// <summary>
	/// Verifies that the location reminder is accepted once its feature is on.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Preferences_LocationFeatureOn_KeepsTheReminder()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		await client.SendAsync<JsonElement>(HttpMethod.Put, "privacy/consents/LocationReminders", new { textVersion = PrivacySettings.CurrentTextVersion });
		await client.SendAsync<JsonElement>(HttpMethod.Put, "privacy/features/LocationReminders", body: null);

		var saved = await client.SendAsync<ShoppingPreferencesView>(HttpMethod.Put, "shopping/preferences", Preferences([], true, 0));

		Assert.Contains("\"isLocationReminderOn\":true", JsonSerializer.Serialize(saved, ApiClient.Json), StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that a zone price counts only in stores of its chain.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Comparison_ZonePrice_NeedsTheChainOfTheStore()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var line = list.Lines.First(candidate => candidate.ToBuy > 0);
		var zone = $"z{Guid.NewGuid():N}";
		var store = await staff.PostAsync<StoreView>("admin/retail/stores", new { chainId = Chain.ColruytId.Value, name = "Colruyt Zone", address = "Brussels", latitude = 50.7, longitude = 4.7, priceZone = zone, isVerified = true });
		var barcode = CatalogApi.Barcode();
		await staff.PostAsync<ProductView>("admin/retail/products", RetailApi.Product(barcode, line.IngredientId, line.Unit.ToString()));
		await client.SendAsync<ShoppingPreferencesView>(HttpMethod.Put, "shopping/preferences", Preferences([store.Id], false, 0));
		await staff.PostAsync<ObservationView>("admin/retail/observations", new { barcode, priceZone = zone, chainId = Chain.CarrefourId.Value, channel = "Shelf", priceEur = 1m, observedAtUtc = DateTimeOffset.UtcNow.AddHours(-1) });

		var other = await client.GetAsync<BasketComparison>($"shopping/lists/{list.Id}/comparison?channel=Shelf");
		await staff.PostAsync<ObservationView>("admin/retail/observations", RetailApi.Price(barcode, null, zone, 2m));
		var own = await client.GetAsync<BasketComparison>($"shopping/lists/{list.Id}/comparison?channel=Shelf");

		Assert.DoesNotContain(other.Quotes.SelectMany(quote => quote.Lines), quoted => quoted.LineId == line.StableId);
		Assert.Contains(own.Quotes.SelectMany(quote => quote.Lines), quoted => quoted.LineId == line.StableId);
	}

	/// <summary>
	/// Verifies that a list computed again during the week no longer asks for the meals of days that are over.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_DuringTheWeek_DropsPastDemand()
	{
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var later = api.CreateAnonymousClient();
			await later.SignInAsync(client.Subject);
			clock.Now = new DateTimeOffset(Monday().AddDays(5).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

			var computed = await later.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/regeneration", new { expectedVersion = list.Version });

			Assert.True(computed.Lines.Sum(line => line.Needed) < list.Lines.Sum(line => line.Needed));
		}
	}

	/// <summary>
	/// Verifies that a list whose lines were all bought on Monday asks nothing more when computed again during the week.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_AfterBuyingEverything_AsksNothingMore()
	{
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var later = api.CreateAnonymousClient();
			await later.SignInAsync(client.Subject);
			clock.Now = new DateTimeOffset(Monday().ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);
			foreach (var line in list.Lines)
			{
				var check = new { isChecked = true, ingredientId = line.IngredientId, quantity = line.ToBuy, packs = line.Packs, operationId = Guid.CreateVersion7(), recordedAtUtc = clock.Now };
				list = await later.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/lines/{line.StableId}/check", check);
			}

			clock.Now = new DateTimeOffset(Monday().AddDays(3).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);
			var computed = await later.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/regeneration", new { expectedVersion = list.Version });

			Assert.DoesNotContain(computed.Lines, line => !line.IsChecked && line.ToBuy > 0);
		}
	}

	/// <summary>
	/// Amounts and products of a line can be changed by its owner, on the version that was read, until it is checked off.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task EditLine_OwnOpenList_ChangesAmountAndProduct()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CreateShopperAsync();
		using var other = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var line = list.Lines.First(candidate => candidate.ToBuy > 0);
		var path = $"shopping/lists/{list.Id}/lines/{line.StableId}";
		var product = await staff.PostAsync<ProductView>("admin/retail/products", RetailApi.Product(CatalogApi.Barcode(), line.IngredientId, line.Unit.ToString()));

		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Shopping.List.NotFound", HttpMethod.Put, path, new { quantity = 5, expectedVersion = list.Version });
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Shopping.Line.NotFound", HttpMethod.Put, $"shopping/lists/{list.Id}/lines/{Guid.CreateVersion7()}", new { quantity = 5, expectedVersion = list.Version });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.Line.Invalid", HttpMethod.Put, path, new { quantity = 0, expectedVersion = list.Version });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.Line.Invalid", HttpMethod.Put, path, new { expectedVersion = list.Version });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Put, path, new { quantity = 5 });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.Line.ProductNotSuitable", HttpMethod.Put, path, new { productId = Guid.CreateVersion7(), expectedVersion = list.Version });
		var changed = await client.SendAsync<ShoppingListView>(HttpMethod.Put, path, new { quantity = 1200, productId = product.Id, expectedVersion = list.Version });
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Shopping.List.VersionMismatch", HttpMethod.Put, path, new { quantity = 5, expectedVersion = list.Version });

		var edited = changed.Lines.Single(candidate => candidate.StableId == line.StableId);
		Assert.Equal((line.Needed, 1200m, product.Id, 3, line.IsManual), (edited.Needed, edited.ToBuy, edited.ProductId!.Value, edited.Packs!.Value, edited.IsManual)); // The product was just chosen.
		var computed = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/regeneration", new { expectedVersion = changed.Version });
		var kept = computed.Lines.Single(candidate => candidate.StableId == line.StableId);
		Assert.Equal((line.Needed, 1200m, product.Id, 3), (kept.Needed, kept.ToBuy, kept.ProductId!.Value, kept.Packs!.Value)); // The choices survive.
		var export = JsonSerializer.Serialize(await client.GetAsync<AccountExport>("account/export"), ApiClient.Json);
		Assert.Contains("\"edits\":\"Quantity, Product\"", export, StringComparison.Ordinal);
		Assert.Contains("\"chosenProduct\":\"Test pack\"", export, StringComparison.Ordinal);
		var checkedOff = await client.PostAsync<ShoppingListView>($"{path}/check", new { isChecked = true, ingredientId = kept.IngredientId, quantity = kept.ToBuy, packs = kept.Packs, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow });
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Shopping.Line.Checked", HttpMethod.Put, path, new { quantity = 5, expectedVersion = checkedOff.Version });
	}

	/// <summary>
	/// Packs seen of one product are never counted as packs of another, even when as many of them fit.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Check_AfterTheLineGotAnotherProduct_BooksTheQuantitySeen()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var line = list.Lines.First(candidate => candidate.ToBuy > 0);
		var path = $"shopping/lists/{list.Id}/lines/{line.StableId}";
		var smaller = await staff.PostAsync<ProductView>("admin/retail/products", Pack(line, 400));
		var larger = await staff.PostAsync<ProductView>("admin/retail/products", Pack(line, 500));
		var seen = await client.SendAsync<ShoppingListView>(HttpMethod.Put, path, new { quantity = 800, productId = smaller.Id, expectedVersion = list.Version });
		await client.SendAsync<ShoppingListView>(HttpMethod.Put, path, new { productId = larger.Id, expectedVersion = seen.Version });

		var late = new { isChecked = true, ingredientId = line.IngredientId, productId = smaller.Id, quantity = 800, packs = 2, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
		var checkedOff = await client.PostAsync<ShoppingListView>($"{path}/check", late);

		var bought = checkedOff.Lines.Single(candidate => candidate.StableId == line.StableId);
		Assert.Equal((800m, null, null, true), (bought.ToBuy, bought.ProductId, bought.Packs, bought.IsChecked));
	}

	/// <summary>
	/// A later check of a checked line keeps the recorded price unless it names another one.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Check_CheckedLineAgain_KeepsThePriceUnlessANewOneIsNamed()
	{
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var line = list.Lines.First(candidate => candidate.ToBuy > 0);
		var path = $"shopping/lists/{list.Id}/lines/{line.StableId}/check";

		async Task<decimal?> CheckAsync(decimal? price)
		{
			var check = new { isChecked = true, actualPriceEur = price, ingredientId = line.IngredientId, quantity = line.ToBuy, packs = line.Packs, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
			var answer = await client.PostAsync<ShoppingListView>(path, check).ConfigureAwait(false);
			return answer.Lines.Single(candidate => candidate.StableId == line.StableId).ActualPriceEur;
		}

		var first = await CheckAsync(2.5m);
		var kept = await CheckAsync(null);
		var replaced = await CheckAsync(3m);

		Assert.Equal((2.5m, 2.5m, 3m), (first, kept, replaced));
	}

	/// <summary>
	/// A line takes an offered substitute, which survives a recomputation until the person's allergies forbid it.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ReplaceLine_Substitute_RespectsAllergies()
	{
		using var client = await CreateShopperAsync();
		using var other = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var (line, substitute) = await SubstitutableAsync(client, list);
		var path = $"shopping/lists/{list.Id}/lines/{line.StableId}/replacement";

		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Shopping.List.NotFound", HttpMethod.Post, path, new { ingredientId = substitute.Id, expectedVersion = list.Version });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.Line.SubstituteNotOffered", HttpMethod.Post, path, new { ingredientId = Guid.CreateVersion7(), expectedVersion = list.Version });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, path, new { expectedVersion = list.Version });
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Shopping.List.VersionMismatch", HttpMethod.Post, path, new { ingredientId = substitute.Id, expectedVersion = list.Version + 1 });
		var replaced = await client.PostAsync<ShoppingListView>(path, new { ingredientId = substitute.Id, expectedVersion = list.Version });
		var computed = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/regeneration", new { expectedVersion = replaced.Version });

		var kept = computed.Lines.Single(candidate => candidate.StableId == line.StableId);
		Assert.Equal((substitute.Id, line.IngredientId, false, line.ToBuy), (kept.IngredientId!.Value, kept.ReplacedIngredient?.Id, kept.IsManual, kept.ToBuy)); // A replaced line has an ingredient.
		Assert.Contains(kept.Substitutes, offered => offered.Id == line.IngredientId);
		var export = JsonSerializer.Serialize(await client.GetAsync<AccountExport>("account/export"), ApiClient.Json);
		Assert.Contains("\"replacedIngredient\":{\"en\":", export, StringComparison.Ordinal);

		await SetAllergiesAsync(client, substitute.Allergens, 1);
		var marked = await client.GetAsync<ShoppingListView>("shopping/lists/current");
		Assert.True(marked.Lines.Single(candidate => candidate.StableId == line.StableId).IsNoLongerAllowed);
		var restored = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/regeneration", new { expectedVersion = computed.Version });
		var original = restored.Lines.Single(candidate => candidate.StableId == line.StableId);
		Assert.Equal((line.IngredientId, null), (original.IngredientId, original.ReplacedIngredient));
		Assert.DoesNotContain(original.Substitutes, offered => offered.Id == substitute.Id);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.Line.SubstituteNotAllowed", HttpMethod.Post, path, new { ingredientId = substitute.Id, expectedVersion = restored.Version });
	}

	/// <summary>
	/// A check made before the line was given another ingredient books nothing; one without the ingredient is refused.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Check_AfterTheLineChangedIngredient_IsRefusedAndKeepsTheNeed()
	{
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var (line, substitute) = await SubstitutableAsync(client, list);
		var path = $"shopping/lists/{list.Id}/lines/{line.StableId}";
		await client.PostAsync<ShoppingListView>($"{path}/replacement", new { ingredientId = substitute.Id, expectedVersion = list.Version });

		var late = new { isChecked = true, ingredientId = line.IngredientId, quantity = line.ToBuy, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Shopping.Line.Changed", HttpMethod.Post, $"{path}/check", late);
		var unnamed = new { isChecked = true, quantity = line.ToBuy, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.Line.Invalid", HttpMethod.Post, $"{path}/check", unnamed);

		var read = await client.GetAsync<ShoppingListView>("shopping/lists/current");
		var kept = read.Lines.Single(candidate => candidate.StableId == line.StableId);
		Assert.Equal((false, line.ToBuy), (kept.IsChecked, kept.ToBuy));
	}

	/// <summary>
	/// An accepted check sent again stays accepted after its line was unticked and given another ingredient.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Check_ReplayAfterTheLineChangedIngredient_StaysAccepted()
	{
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var (line, substitute) = await SubstitutableAsync(client, list);
		var path = $"shopping/lists/{list.Id}/lines/{line.StableId}";
		var check = new { isChecked = true, ingredientId = line.IngredientId, quantity = line.ToBuy, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
		await client.PostAsync<ShoppingListView>($"{path}/check", check);
		var untick = new { isChecked = false, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
		var unticked = await client.PostAsync<ShoppingListView>($"{path}/check", untick);
		await client.PostAsync<ShoppingListView>($"{path}/replacement", new { ingredientId = substitute.Id, expectedVersion = unticked.Version });

		var replayed = await client.PostAsync<ShoppingListView>($"{path}/check", check);

		Assert.False(replayed.Lines.Single(candidate => candidate.StableId == line.StableId).IsChecked);
	}

	/// <summary>
	/// An allergy added after the list was made marks the line, and the ingredient it forbids cannot be chosen again.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ReplaceLine_UndoToForbiddenOriginal_IsRefused()
	{
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var (line, substitute) = await SubstitutableAsync(client, list);
		var original = Assert.Single(await client.GetAsync<List<IngredientSummaryView>>($"ingredients/by-id?id={line.IngredientId}"));
		var forbidden = original.Allergens.Except(substitute.Allergens).ToList();
		Assert.NotEmpty(forbidden);
		var path = $"shopping/lists/{list.Id}/lines/{line.StableId}/replacement";

		await SetAllergiesAsync(client, forbidden, 1);
		var marked = await client.GetAsync<ShoppingListView>("shopping/lists/current");
		var replaced = await client.PostAsync<ShoppingListView>(path, new { ingredientId = substitute.Id, expectedVersion = list.Version });

		Assert.True(marked.Lines.Single(candidate => candidate.StableId == line.StableId).IsNoLongerAllowed);
		var changed = replaced.Lines.Single(candidate => candidate.StableId == line.StableId);
		Assert.False(changed.IsNoLongerAllowed);
		Assert.DoesNotContain(changed.Substitutes, offered => offered.Id == original.Id);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.Line.SubstituteNotAllowed", HttpMethod.Post, path, new { ingredientId = original.Id, expectedVersion = replaced.Version });
	}

	/// <summary>
	/// A substitute that applied professional guidance excludes is refused.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ReplaceLine_GuidanceExclusion_IsRefused()
	{
		using var client = await CreateShopperAsync();
		await client.EnableAsync("HealthProfile", "ProfessionalGuidance");
		await client.SendAsync<HealthProfileView>(HttpMethod.Put, "health/profile", HealthApi.Profile());
		await client.PostAsync<WeightView>("health/weights", HealthApi.Weight(-1, 80));
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var (line, substitute) = await SubstitutableAsync(client, list);
		var record = await client.PostAsync<GuidanceView>("health/guidance", new { kind = "Dietitian", receivedOn = HealthApi.Date(-1), avoidIngredientTags = new[] { substitute.Id.ToString() } });
		await client.PostAsync<GuidanceView>($"health/guidance/{record.Id}/application", body: null);

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.Line.SubstituteNotAllowed", HttpMethod.Post, $"shopping/lists/{list.Id}/lines/{line.StableId}/replacement", new { ingredientId = substitute.Id, expectedVersion = list.Version });
	}

	/// <summary>
	/// A line takes the whole name of an ingredient, also one far longer than a typed name may be.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task AddLine_IngredientWithLongName_KeepsTheWholeName()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CreateShopperAsync();
		var name = $"Long {new string('a', LocalizedText.MaximumLength - 5)}";
		var ingredient = await PublishIngredientAsync(staff, name, gramsPerPiece: null);
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());

		var added = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/lines", new { ingredientId = ingredient, quantity = 2, unit = "Gram" });

		Assert.Equal(name, added.Lines.Single(line => line.IsManual).Name);
	}

	/// <summary>
	/// A pack holding a fraction of pieces is counted the same after it was stored.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task EditLine_PackOfConvertedPieces_CountsWholePacksAfterStorage()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CreateShopperAsync();
		var ingredient = await PublishIngredientAsync(staff, $"Piece goods {Guid.NewGuid():N}", gramsPerPiece: 6);
		var product = await staff.PostAsync<ProductView>("admin/retail/products", RetailApi.Product(CatalogApi.Barcode(), ingredient, "Gram"));
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var added = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/lines", new { ingredientId = ingredient, quantity = 100, unit = "Piece" });
		var path = $"shopping/lists/{list.Id}/lines/{added.Lines.Single(line => line.IsManual).StableId}";
		var chosen = await client.SendAsync<ShoppingListView>(HttpMethod.Put, path, new { productId = product.Id, expectedVersion = added.Version });

		var changed = await client.SendAsync<ShoppingListView>(HttpMethod.Put, path, new { quantity = 250, expectedVersion = chosen.Version });

		var line = changed.Lines.Single(candidate => candidate.IsManual);
		Assert.Equal((3, 83.333m), (line.Packs!.Value, line.PackQuantity!.Value)); // The line has a product.
	}

	/// <summary>
	/// A list whose period is over is refused and stays as it was.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_AfterTheWindow_IsRefused()
	{
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var later = api.CreateAnonymousClient();
			await later.SignInAsync(client.Subject);
			clock.Now = new DateTimeOffset(Monday().AddDays(8).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

			await later.AssertFailsAsync(HttpStatusCode.Conflict, "Shopping.List.WindowOver", HttpMethod.Post, $"shopping/lists/{list.Id}/regeneration", new { expectedVersion = list.Version });
		}

		var unchanged = await client.GetAsync<ShoppingListView>("shopping/lists/current");
		Assert.Equal((list.Version, list.Lines.Count), (unchanged.Version, unchanged.Lines.Count));
	}

	/// <summary>
	/// A line with a unit or aisle that does not exist, or an amount that rounds to nothing, is refused.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task AddLine_InvalidUnitAisleOrAmount_IsRefused()
	{
		using var client = await CreateShopperAsync();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", Window());
		var path = $"shopping/lists/{list.Id}/lines";
		object[] bodies =
		[
			new { name = "Candles", quantity = 2, unit = 99 },
			new { name = "Candles", quantity = 2, unit = "99" },
			new { name = "Candles", quantity = 2, unit = "Bushel" },
			new { name = "Candles", quantity = 2, unit = "Piece", aisle = 99 },
			new { name = "Candles", quantity = 2, unit = "Piece", aisle = "99" },
			new { name = "Candles", quantity = 0.0004, unit = "Piece" },
		];

		foreach (var body in bodies)
		{
			await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, path, body);
		}

		Assert.Equal(list.Version, (await client.GetAsync<ShoppingListView>("shopping/lists/current")).Version);
	}

	/// <summary>
	/// Changing and replacing lines need the shopping feature.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ChangeLine_FeatureOff_IsForbidden()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var path = $"shopping/lists/{Guid.CreateVersion7()}/lines/{Guid.CreateVersion7()}";

		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Put, path, new { quantity = 5, expectedVersion = 1 });
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, $"{path}/replacement", new { ingredientId = Guid.CreateVersion7(), expectedVersion = 1 });
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives next Monday.
	/// </summary>
	/// <returns>The date.</returns>
	private static DateOnly Monday()
	{
		var today = DateOnly.FromDateTime(DateTime.UtcNow);
		return today.AddDays(7 - (((int)today.DayOfWeek + 6) % 7));
	}

	/// <summary>
	/// Describes a product for the ingredient of a line with its own pack size.
	/// </summary>
	/// <param name="line">The line.</param>
	/// <param name="size">The content of a pack, in the unit of the line.</param>
	/// <returns>The body.</returns>
	private static object Pack(ShoppingLineView line, int size) =>
		new { name = $"Pack of {size}", barcode = CatalogApi.Barcode(), packQuantity = size, packUnit = line.Unit.ToString(), ingredientId = line.IngredientId, aisle = "Other", source = "Test" };

	/// <summary>
	/// Writes a date.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>The text.</returns>
	private static string Format(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

	/// <summary>
	/// Gives next week as a trip window.
	/// </summary>
	/// <returns>The body.</returns>
	private static object Window() => new { from = Format(Monday()), to = Format(Monday().AddDays(6)) };

	/// <summary>
	/// Builds the body of the shopping choices.
	/// </summary>
	/// <param name="storeIds">The preferred stores.</param>
	/// <param name="isLocationReminderOn">The location reminder.</param>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <returns>The body.</returns>
	private static object Preferences(Guid[] storeIds, bool isLocationReminderOn, int expectedVersion) => new
	{
		shoppingDay = "Saturday",
		shoppingTime = "10:00:00",
		storeIds,
		channel = "Shelf",
		isEveningSummaryOn = false,
		eveningSummaryTime = "18:00:00",
		isLocationReminderOn,
		expectedVersion,
	};

	/// <summary>
	/// Finds a line to buy that offers a substitute holding an allergen.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <param name="list">The list.</param>
	/// <returns>The line and its substitute.</returns>
	private static async Task<(ShoppingLineView Line, IngredientSummaryView Substitute)> SubstitutableAsync(ApiClient client, ShoppingListView list)
	{
		var offered = list.Lines.Where(line => line.ToBuy > 0).SelectMany(line => line.Substitutes.Select(substitute => (Line: line, substitute.Id))).ToList();
		Assert.NotEmpty(offered);
		var details = await client.GetAsync<List<IngredientSummaryView>>($"ingredients/by-id?{string.Join('&', offered.Select(entry => $"id={entry.Id}"))}").ConfigureAwait(false);
		var found = offered.First(entry => entry.Id != entry.Line.IngredientId && details.Any(detail => detail.Id == entry.Id && detail.Allergens.Count > 0));
		return (found.Line, details.Single(detail => detail.Id == found.Id));
	}

	/// <summary>
	/// Publishes an ingredient measured in grams.
	/// </summary>
	/// <param name="staff">The staff client.</param>
	/// <param name="name">The English name.</param>
	/// <param name="gramsPerPiece">The weight of a piece, when it is sold by piece.</param>
	/// <returns>Its identifier.</returns>
	private static async Task<Guid> PublishIngredientAsync(ApiClient staff, string name, int? gramsPerPiece)
	{
		var ingredient = await staff.PostAsync<IngredientRecordView>("admin/catalog/ingredients", new
		{
			details = new
			{
				name = new { en = name },
				nutrients = new { kcal = 100 },
				allergens = Array.Empty<string>(),
				dietTags = Array.Empty<string>(),
				tags = Array.Empty<string>(),
				groups = Array.Empty<string>(),
				unit = "Gram",
				aisle = "Pantry",
				isPantryStaple = false,
				gramsPerPiece,
				source = new { name = "Test", license = "Test", retrievedOn = "2026-12-01" },
			},
		}).ConfigureAwait(false);
		using var published = await staff.SendAsync(HttpMethod.Post, $"admin/catalog/ingredients/{ingredient.Id}/publish").ConfigureAwait(false);
		published.EnsureSuccessStatusCode();
		return ingredient.Id;
	}

	/// <summary>
	/// Records allergies of a shopper.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <param name="allergies">The allergens.</param>
	/// <param name="expectedVersion">The version of the meal preferences.</param>
	/// <returns>A task that completes when they are stored.</returns>
	private static Task<MealPreferencesView> SetAllergiesAsync(ApiClient client, IReadOnlyList<Allergen> allergies, int expectedVersion) =>
		client.SendAsync<MealPreferencesView>(HttpMethod.Put, "meals/preferences", MealChoices(allergies, expectedVersion));

	/// <summary>
	/// Builds the body of the meal preferences.
	/// </summary>
	/// <param name="allergies">The allergens.</param>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <returns>The body.</returns>
	private static object MealChoices(IReadOnlyList<Allergen> allergies, int expectedVersion) => new
	{
		expectedVersion,
		details = new
		{
			diets = Array.Empty<string>(),
			allergies,
			dislikedIngredientIds = Array.Empty<Guid>(),
			cuisines = Array.Empty<string>(),
			maxPrepMinutesWeekday = 120,
			maxPrepMinutesWeekend = 120,
			equipment = Kitchen,
			servings = 2,
			mealKinds = Meals,
			eatingOut = Array.Empty<object>(),
			repetitionLimit = 3,
			batchCooking = true,
			batchWeekday = "Sunday",
		},
	};

	/// <summary>
	/// Signs a person in with a confirmed week of meals, a pantry and shopping.
	/// </summary>
	/// <returns>The client.</returns>
	private async Task<ApiClient> CreateShopperAsync()
	{
		var client = await CatalogApi.CreatePersonAsync(server.Api, "Meals", "Pantry", "Shopping").ConfigureAwait(false);
		await SetAllergiesAsync(client, [], 0).ConfigureAwait(false);
		var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{Format(Monday())}/proposals", new { seed = 1 }).ConfigureAwait(false);
		await client.PostAsync<MealPlanView>($"meals/proposals/{proposal.Id}/confirm", new { expectedVersion = proposal.Version }).ConfigureAwait(false);
		return client;
	}
	#endregion
}
