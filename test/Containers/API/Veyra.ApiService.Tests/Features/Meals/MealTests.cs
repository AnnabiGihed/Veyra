namespace Veyra.ApiService.Tests.Features.Meals;

using System.Globalization;
using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Catalog.Browse;
using Veyra.Application.Features.FoodTracking;
using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Meals.Unavailable;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies preferences, proposals, confirmation and changes of a week.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class MealTests(PostgresServer server)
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

	#region Safety Tests
	/// <summary>
	/// No proposal, alternative or regeneration ever holds a recipe with an allergen of the person.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Propose_Allergies_NeverPlansThem()
	{
		using var client = await CreateAsync(["Milk", "Gluten"]);

		for (var seed = 0; seed < 3; seed++)
		{
			var plan = await client.PostAsync<MealPlanView>($"meals/plans/{NextMonday()}/proposals", new { seed });

			await AssertFreeOfAsync(client, plan.Slots);
		}

		var active = await ConfirmAsync(client);
		var slot = active.Slots.First(meal => meal.State == SlotState.Planned);
		var alternatives = await client.GetAsync<List<MealSlotView>>($"meals/plans/{NextMonday()}/slots/{slot.StableId}/alternatives");
		await AssertFreeOfAsync(client, alternatives);
	}
	#endregion

	#region Plan Tests
	/// <summary>
	/// A confirmed week changes by new revisions: a swap, a lock that survives regeneration and a skipped meal.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ChangeSlots_ActivePlan_CreatesRevisions()
	{
		using var client = await CreateAsync([]);
		var active = await ConfirmAsync(client);
		var week = NextMonday();
		var dinner = active.Slots.First(meal => meal.Kind == MealKind.Dinner && meal.State == SlotState.Planned);
		var alternatives = await client.GetAsync<List<MealSlotView>>($"meals/plans/{week}/slots/{dinner.StableId}/alternatives");
		Assert.Equal(3, alternatives.Count);

		var swapped = await client.PostAsync<MealPlanView>($"meals/plans/{week}/slots/{dinner.StableId}/swap", new { recipeId = alternatives[0].RecipeId, expectedRevision = active.Revision });
		var locked = await client.SendAsync<MealPlanView>(HttpMethod.Put, $"meals/plans/{week}/slots/{dinner.StableId}/lock", new { expectedRevision = swapped.Revision });
		var regenerated = await client.PostAsync<MealPlanView>($"meals/plans/{week}/regeneration", new { seed = 77, expectedRevision = locked.Revision });
		var lunch = regenerated.Slots.First(meal => meal.Kind == MealKind.Lunch);
		var skipped = await client.SendAsync<MealPlanView>(HttpMethod.Put, $"meals/plans/{week}/slots/{lunch.StableId}/eating-out", new { state = "Skipped", expectedRevision = regenerated.Revision });

		var kept = skipped.Slots.Single(meal => meal.StableId == dinner.StableId);
		Assert.Equal((alternatives[0].RecipeId, true), (kept.RecipeId, kept.IsLocked));
		Assert.Equal(SlotState.Skipped, skipped.Slots.Single(meal => meal.StableId == lunch.StableId).State);
		Assert.Equal(active.Revision + 4, skipped.Revision);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Meals.Plan.VersionMismatch", HttpMethod.Post, $"meals/plans/{week}/regeneration", new { expectedRevision = active.Revision });
	}

	/// <summary>
	/// A proposal made before the preferences changed cannot be confirmed.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Confirm_PreferencesChanged_Conflicts()
	{
		using var client = await CreateAsync([]);
		var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{NextMonday()}/proposals", new { });

		await SavePreferencesAsync(client, ["Eggs"], 1);

		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Meals.Plan.InputsChanged", HttpMethod.Post, $"meals/proposals/{proposal.Id}/confirm", new { expectedVersion = proposal.Version });
	}

	/// <summary>
	/// An ingredient that is not to be had replans the meals that need it.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SetUnavailable_UsedIngredient_RevisesThePlan()
	{
		using var client = await CreateAsync([]);
		var active = await ConfirmAsync(client);
		var planned = active.Slots.First(meal => meal.State == SlotState.Planned);
		var recipe = await client.GetAsync<RecipeView>($"recipes/{planned.RecipeId}");
		var missing = recipe.Lines.First(line => !line.IsOptional && line.Substitutes.Count == 0).Ingredient.Id;

		var changed = await client.SendAsync<UnavailableIngredientsView>(HttpMethod.Put, "meals/unavailable-ingredients", new { ingredientIds = new[] { missing } });

		var revision = Assert.Single(changed.RevisedPlans);
		Assert.Equal(active.Revision + 1, revision.Revision);
		foreach (var meal in revision.Slots.Where(meal => meal.State == SlotState.Planned))
		{
			var used = await client.GetAsync<RecipeView>($"recipes/{meal.RecipeId}");
			Assert.DoesNotContain(used.Lines.Where(line => !line.IsOptional && line.Substitutes.Count == 0), line => line.Ingredient.Id == missing);
			Assert.False(meal.NeedsReplacement);
		}
	}

	/// <summary>
	/// An ingredient that is not to be had never changes the meals of days that are past.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SetUnavailable_DuringTheWeek_KeepsPastMeals()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await CatalogApi.CreatePersonAsync(api, "Meals");
			await SavePreferencesAsync(client, [], 0);
			var active = await ConfirmAsync(client);
			var wednesday = Monday().AddDays(2);
			var first = active.Slots.First(meal => meal.State == SlotState.Planned && meal.Date == Monday());
			var recipe = await client.GetAsync<RecipeView>($"recipes/{first.RecipeId}");
			var missing = recipe.Lines.First(line => !line.IsOptional).Ingredient.Id;
			clock.Now = new DateTimeOffset(wednesday.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

			await client.SendAsync<UnavailableIngredientsView>(HttpMethod.Put, "meals/unavailable-ingredients", new { ingredientIds = new[] { missing } });

			var after = await client.GetAsync<MealPlanView>($"meals/plans/{NextMonday()}");
			Assert.Equal(
				active.Slots.Where(meal => meal.Date < wednesday).Select(meal => (meal.Date, meal.Kind, meal.State, meal.RecipeId)),
				after.Slots.Where(meal => meal.Date < wednesday).Select(meal => (meal.Date, meal.Kind, meal.State, meal.RecipeId)));
		}
	}

	/// <summary>
	/// Planning needs the feature, a Monday, and exports with the account.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Plan_RulesOfAccess_AreEnforced()
	{
		using var off = await server.Api.CreateSignedInClientAsync();
		await off.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, $"meals/plans/{NextMonday()}/proposals", new { });
		using var client = await CreateAsync([]);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Meals.Plan.NotAMonday", HttpMethod.Post, $"meals/plans/{Format(Monday().AddDays(1))}/proposals", new { });
		var active = await ConfirmAsync(client);
		using var other = await CreateAsync([]);
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Meals.Plan.NotFound", HttpMethod.Get, $"meals/proposals/{active.Id}");
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Meals.Plan.NotFound", HttpMethod.Get, $"meals/plans/{NextMonday()}");

		var export = await client.GetAsync<AccountExport>("account/export");

		Assert.Contains("\"meals\"", JsonSerializer.Serialize(export, ApiClient.Json), StringComparison.Ordinal);
	}

	/// <summary>
	/// A planned meal can be logged by its identifier, and deleting the account removes the meal and food records.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task LogPlannedMeal_ThenDeleteAccount_RemovesEverything()
	{
		using var client = await CreateAsync([]);
		await client.EnableAsync("FoodTracking");
		var account = await client.GetAsync<AccountProfile>("account");
		var active = await ConfirmAsync(client);
		var planned = active.Slots.First(meal => meal.State == SlotState.Planned);

		var entry = await client.PostAsync<FoodEntryView>("tracking/entries", new
		{
			operationId = Guid.CreateVersion7(),
			recordedAtUtc = DateTimeOffset.UtcNow,
			source = "PlannedMeal",
			referenceId = planned.StableId,
			quantity = 1,
			meal = "Dinner",
			consumedAtUtc = DateTimeOffset.UtcNow,
		});
		using var deleted = await client.SendAsync(HttpMethod.Delete, "account");

		Assert.Equal((FoodSource.PlannedMeal, planned.RecipeName), (entry.Source, entry.Name));
		Assert.True(entry.Nutrients.Kcal > 0);
		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
		var owner = new AccountId(account.AccountId);
		var context = server.CreateContext();
		await using (context)
		{
			Assert.False(await context.Set<MealPlan>().AnyAsync(row => row.AccountId == owner));
			Assert.False(await context.Set<MealPreferences>().AnyAsync(row => row.Id == owner));
			Assert.False(await context.Set<FoodEntry>().AnyAsync(row => row.AccountId == owner));
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Signs a person in with meal planning and allergies.
	/// </summary>
	/// <param name="allergies">The allergies.</param>
	/// <returns>The client.</returns>
	private async Task<ApiClient> CreateAsync(string[] allergies)
	{
		var client = await CatalogApi.CreatePersonAsync(server.Api, "Meals").ConfigureAwait(false);
		await SavePreferencesAsync(client, allergies, 0).ConfigureAwait(false);
		return client;
	}

	/// <summary>
	/// Saves preferences with generous time and every equipment.
	/// </summary>
	/// <param name="client">The client.</param>
	/// <param name="allergies">The allergies.</param>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <returns>The stored preferences.</returns>
	private static Task<MealPreferencesView> SavePreferencesAsync(ApiClient client, string[] allergies, int expectedVersion) =>
		client.SendAsync<MealPreferencesView>(HttpMethod.Put, "meals/preferences", new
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
		});

	/// <summary>
	/// Proposes and confirms the next week.
	/// </summary>
	/// <param name="client">The client.</param>
	/// <returns>The plan in force.</returns>
	private static async Task<MealPlanView> ConfirmAsync(ApiClient client)
	{
		var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{NextMonday()}/proposals", new { seed = 1 }).ConfigureAwait(false);
		return await client.PostAsync<MealPlanView>($"meals/proposals/{proposal.Id}/confirm", new { expectedVersion = proposal.Version }).ConfigureAwait(false);
	}

	/// <summary>
	/// Checks every planned recipe for milk and gluten after substitutions.
	/// </summary>
	/// <param name="client">The client.</param>
	/// <param name="meals">The meals.</param>
	/// <returns>A task that completes with the check.</returns>
	private static async Task AssertFreeOfAsync(ApiClient client, IReadOnlyList<MealSlotView> meals)
	{
		var ingredients = new Dictionary<Guid, IReadOnlyList<Allergen>>();
		var page = await client.GetAsync<Application.Features.Shared.PageResult<IngredientSummaryView>>("ingredients?pageSize=100").ConfigureAwait(false);
		foreach (var item in page.Items)
		{
			ingredients[item.Id] = item.Allergens;
		}

		foreach (var meal in meals.Where(meal => meal.State == SlotState.Planned))
		{
			var recipe = await client.GetAsync<RecipeView>($"recipes/{meal.RecipeId}").ConfigureAwait(false);
			var used = recipe.Lines
				.Where(line => meal.Omitted.All(omitted => omitted.Id != line.Ingredient.Id))
				.Select(line => meal.Substitutions.FirstOrDefault(change => change.Ingredient.Id == line.Ingredient.Id)?.Replacement.Id ?? line.Ingredient.Id);
			Assert.All(used, id => Assert.DoesNotContain(ingredients.GetValueOrDefault(id, []), allergen => allergen is Allergen.Milk or Allergen.Gluten));
		}
	}

	/// <summary>
	/// Gives the first day of next week.
	/// </summary>
	/// <returns>The date.</returns>
	private static DateOnly Monday()
	{
		var today = DateOnly.FromDateTime(DateTime.UtcNow);
		return today.AddDays(7 - (((int)today.DayOfWeek + 6) % 7));
	}

	/// <summary>
	/// Writes a date for a path.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>The text.</returns>
	private static string Format(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

	/// <summary>
	/// Gives the first day of next week for a path.
	/// </summary>
	/// <returns>The text.</returns>
	private static string NextMonday() => Format(Monday());
	#endregion
}
