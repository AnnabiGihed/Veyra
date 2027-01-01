namespace Veyra.ApiService.Tests.Features.Meals;

using System.Globalization;
using System.Net;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Catalog.Browse;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies withdrawn content, past days, changes between proposal and confirmation and the exclusions of
///               guidance.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class MealSafetyTests(PostgresServer server)
{
	#region Static Instances
	/// <summary>
	/// The equipment of a kitchen that can cook every recipe of the tests.
	/// </summary>
	private static readonly string[] Kitchen = ["Oven", "Hob", "Microwave", "Blender"];

	/// <summary>
	/// The meals of a day.
	/// </summary>
	private static readonly string[] Meals = ["Breakfast", "Lunch", "Dinner"];

	/// <summary>
	/// The meal kind of the staff recipe.
	/// </summary>
	private static readonly string[] DinnerOnly = ["Dinner"];

	/// <summary>
	/// The equipment of the staff recipe.
	/// </summary>
	private static readonly string[] HobOnly = ["Hob"];
	#endregion

	#region Withdrawn Content Tests
	/// <summary>
	/// A withdrawn recipe, or a withdrawn ingredient of it, is flagged on the plan and blocks a proposal that holds it.
	/// </summary>
	/// <param name="isIngredient">Whether the ingredient is withdrawn rather than the recipe.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task Withdraw_PlannedContent_FlagsItAndRefusesConfirmation(bool isIngredient)
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		var grain = await PublishIngredientAsync(staff);
		var recipe = await staff.PostAsync<RecipeRecordView>("admin/catalog/recipes", Recipe($"Plain grain {Guid.NewGuid():N}", grain));
		using var published = await staff.SendAsync(HttpMethod.Post, $"admin/catalog/recipes/{recipe.Id}/publish");
		published.EnsureSuccessStatusCode();
		using var client = await CreateAsync(server.Api);
		var week = Format(Monday(1));
		var active = await ConfirmAsync(client, week);
		var dinner = active.Slots.First(meal => meal.Kind == MealKind.Dinner && meal.State == SlotState.Planned);
		var swapped = await client.PostAsync<MealPlanView>($"meals/plans/{week}/slots/{dinner.StableId}/swap", new { recipeId = recipe.Id, expectedRevision = active.Revision });
		await client.SendAsync<MealPlanView>(HttpMethod.Put, $"meals/plans/{week}/slots/{dinner.StableId}/lock", new { expectedRevision = swapped.Revision });
		var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{week}/proposals", new { seed = 3 });

		var target = isIngredient ? $"ingredients/{grain}" : $"recipes/{recipe.Id}";
		using var withdrawn = await staff.SendAsync(HttpMethod.Post, $"admin/catalog/{target}/withdraw");
		withdrawn.EnsureSuccessStatusCode();

		var after = await client.GetAsync<MealPlanView>($"meals/plans/{week}");
		var flagged = after.Slots.Single(meal => meal.StableId == dinner.StableId);
		Assert.Equal((true, isIngredient ? MealConstraint.Unavailable : MealConstraint.Withdrawn), (flagged.NeedsReplacement, flagged.ReplacementReason));
		await client.AssertFailsAsync(HttpStatusCode.Conflict, null, HttpMethod.Post, $"meals/proposals/{proposal.Id}/confirm", new { expectedVersion = proposal.Version });
		var fresh = await client.PostAsync<MealPlanView>($"meals/plans/{week}/proposals", new { seed = 3 });
		Assert.DoesNotContain(fresh.Slots, meal => meal.RecipeId == recipe.Id);
	}
	#endregion

	#region Change Tests
	/// <summary>
	/// A lock, a swap or a skip after a proposal makes that proposal stale.
	/// </summary>
	/// <param name="change">The change made in between.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("lock")]
	[InlineData("swap")]
	[InlineData("eating-out")]
	public async Task Confirm_ActivePlanChanged_Conflicts(string change)
	{
		using var client = await CreateAsync(server.Api);
		var week = Format(Monday(1));
		var active = await ConfirmAsync(client, week);
		var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{week}/proposals", new { seed = 5 });
		var dinner = active.Slots.First(meal => meal.Kind == MealKind.Dinner && meal.State == SlotState.Planned);
		var path = $"meals/plans/{week}/slots/{dinner.StableId}";

		if (string.Equals(change, "swap", StringComparison.Ordinal))
		{
			var alternatives = await client.GetAsync<List<MealSlotView>>($"{path}/alternatives");
			await client.PostAsync<MealPlanView>($"{path}/swap", new { recipeId = alternatives[0].RecipeId, expectedRevision = active.Revision });
		}
		else
		{
			await client.SendAsync<MealPlanView>(HttpMethod.Put, $"{path}/{change}", new { state = "Skipped", expectedRevision = active.Revision });
		}

		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Meals.Plan.ActivePlanChanged", HttpMethod.Post, $"meals/proposals/{proposal.Id}/confirm", new { expectedVersion = proposal.Version });
	}

	/// <summary>
	/// Keeping a leftover meal in a new proposal also keeps the dish it comes from.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Propose_LockedLeftover_KeepsItsSource()
	{
		using var client = await CreateAsync(server.Api);
		var week = Format(Monday(1));
		var active = await ConfirmAsync(client, week);
		var leftover = active.Slots.First(meal => meal.State == SlotState.Planned && meal.CookedOn < meal.Date && meal.CookedOn >= Monday(1));
		await client.SendAsync<MealPlanView>(HttpMethod.Put, $"meals/plans/{week}/slots/{leftover.StableId}/lock", new { expectedRevision = active.Revision });

		var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{week}/proposals", new { seed = 91 });

		Assert.Contains(proposal.Slots, meal => meal.Date == leftover.CookedOn && meal.RecipeId == leftover.RecipeId && meal.CookedOn == leftover.CookedOn);
	}

	/// <summary>
	/// Days that are over keep their meals through every way of planning, and cannot be changed.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Plan_DuringTheWeek_NeverChangesPastMeals()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await CreateAsync(api);
			var week = Format(Monday(1));
			var active = await ConfirmAsync(client, week);
			var wednesday = Monday(1).AddDays(2);
			var past = active.Slots.First(meal => meal.Date == Monday(1) && meal.State == SlotState.Planned);
			clock.Now = new DateTimeOffset(wednesday.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

			await client.AssertFailsAsync(HttpStatusCode.Conflict, "Meals.Plan.PastMeal", HttpMethod.Put, $"meals/plans/{week}/slots/{past.StableId}/lock", new { expectedRevision = active.Revision });
			var regenerated = await client.PostAsync<MealPlanView>($"meals/plans/{week}/regeneration", new { seed = 12, expectedRevision = active.Revision });
			AssertSamePast(active, regenerated, wednesday);
			var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{week}/proposals", new { seed = 13 });
			AssertSamePast(active, proposal, wednesday);
			var confirmed = await client.PostAsync<MealPlanView>($"meals/proposals/{proposal.Id}/confirm", new { expectedVersion = proposal.Version });
			AssertSamePast(active, confirmed, wednesday);

			clock.Now = new DateTimeOffset(Monday(2).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);
			await client.AssertFailsAsync(HttpStatusCode.Conflict, "Meals.Plan.PastWeek", HttpMethod.Post, $"meals/plans/{week}/proposals", new { });
		}
	}
	#endregion

	#region Guidance Tests
	/// <summary>
	/// An everyday word is stored as the value it means, an unknown one is refused by name, and the plan obeys.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Guidance_Exclusions_AreResolvedAndObeyed()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		await client.EnableAsync("ProfessionalGuidance", "Meals");
		await SavePreferencesAsync(client);

		var offered = await client.GetAsync<List<Domain.Features.Health.GuidanceExclusionEntry>>("health/guidance/exclusions");
		using var unknown = await client.SendAsync(HttpMethod.Post, "health/guidance", Content("kryptonite"));
		var record = await client.PostAsync<GuidanceView>("health/guidance", Content("lactose"));
		await client.PostAsync<GuidanceView>($"health/guidance/{record.Id}/application", body: null);
		var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{Format(Monday(1))}/proposals", new { seed = 2 });

		Assert.Contains(offered, entry => string.Equals(entry.Value, "Dairy", StringComparison.Ordinal));
		Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
		Assert.Contains("kryptonite", await unknown.Content.ReadAsStringAsync(), StringComparison.Ordinal);
		Assert.Contains("Dairy", System.Text.Json.JsonSerializer.Serialize(record, ApiClient.Json), StringComparison.Ordinal);
		foreach (var meal in proposal.Slots.Where(meal => meal.State == SlotState.Planned))
		{
			var recipe = await client.GetAsync<RecipeView>($"recipes/{meal.RecipeId}");
			var used = recipe.Lines
				.Where(line => meal.Omitted.All(omitted => omitted.Id != line.Ingredient.Id) && meal.Substitutions.All(change => change.Ingredient.Id != line.Ingredient.Id))
				.Select(line => line.Ingredient.Id)
				.Concat(meal.Substitutions.Select(change => change.Replacement.Id))
				.ToHashSet();
			var ingredients = await client.GetAsync<PageResult<IngredientSummaryView>>("ingredients?pageSize=100");
			Assert.DoesNotContain(ingredients.Items.Where(item => used.Contains(item.Id)), item => item.Allergens.Contains(Allergen.Milk));
		}
	}

	/// <summary>
	/// A vegetarian week can still be filled with the sample recipes.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Propose_Vegetarian_FillsTheWeek()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Meals");
		await SavePreferencesAsync(client, "Vegetarian");

		var plan = await client.PostAsync<MealPlanView>($"meals/plans/{Format(Monday(1))}/proposals", new { seed = 4 });

		Assert.DoesNotContain(plan.Slots, meal => meal.State == SlotState.Infeasible);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Publishes an ingredient of its own, so that withdrawing it touches no other test.
	/// </summary>
	/// <param name="staff">A staff client.</param>
	/// <returns>The identifier of the new, published ingredient.</returns>
	private static async Task<Guid> PublishIngredientAsync(ApiClient staff)
	{
		var ingredient = await staff.PostAsync<IngredientRecordView>("admin/catalog/ingredients", new
		{
			details = new
			{
				name = new { en = $"Grain {Guid.NewGuid():N}", fr = "Grain", nl = "Graan" },
				nutrients = new { kcal = 350 },
				allergens = Array.Empty<string>(),
				dietTags = Array.Empty<string>(),
				tags = Array.Empty<string>(),
				groups = Array.Empty<string>(),
				unit = "Gram",
				aisle = "Pantry",
				isPantryStaple = false,
				source = new { name = "Test", license = "Test", retrievedOn = "2026-12-01" },
			},
		}).ConfigureAwait(false);
		using var published = await staff.SendAsync(HttpMethod.Post, $"admin/catalog/ingredients/{ingredient.Id}/publish").ConfigureAwait(false);
		published.EnsureSuccessStatusCode();
		return ingredient.Id;
	}

	/// <summary>
	/// Builds advice that avoids one thing.
	/// </summary>
	/// <param name="term">The term as typed.</param>
	/// <returns>A dietitian's guidance that avoids one ingredient tag.</returns>
	private static object Content(string term) => new { kind = "Dietitian", receivedOn = HealthApi.Date(-1), avoidIngredientTags = new[] { term } };

	/// <summary>
	/// Builds a one ingredient dinner.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="ingredientId">The ingredient.</param>
	/// <returns>A dinner recipe with that one ingredient.</returns>
	private static object Recipe(string name, Guid ingredientId) => new
	{
		content = new
		{
			name = new { en = name, fr = name, nl = name },
			cuisine = "Other",
			servings = 2,
			mealKinds = DinnerOnly,
			lines = new[] { new { ingredientId, quantity = 100, unit = "Gram", isOptional = false, substituteIds = Array.Empty<Guid>() } },
			steps = new[] { new { text = new { en = "Cook.", fr = "Cuire.", nl = "Koken." }, minutes = 10, isActive = true } },
			equipment = HobOnly,
			prepMinutes = 5,
			activeCookMinutes = 10,
			passiveCookMinutes = 0,
			cleaningMinutes = 5,
			storageRules = Array.Empty<object>(),
		},
	};

	/// <summary>
	/// Stores the preferences of a person who cooks in batches.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <param name="diets">The diets.</param>
	/// <returns>A task that yields the saved meal preferences.</returns>
	private static Task<MealPreferencesView> SavePreferencesAsync(ApiClient client, params string[] diets) =>
		client.SendAsync<MealPreferencesView>(HttpMethod.Put, "meals/preferences", new
		{
			expectedVersion = 0,
			details = new
			{
				diets,
				allergies = Array.Empty<string>(),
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
	/// Creates a person ready to plan.
	/// </summary>
	/// <param name="api">The API.</param>
	/// <returns>The signed-in client.</returns>
	private static async Task<ApiClient> CreateAsync(ApiFactory api)
	{
		var client = await CatalogApi.CreatePersonAsync(api, "Meals").ConfigureAwait(false);
		await SavePreferencesAsync(client).ConfigureAwait(false);
		return client;
	}

	/// <summary>
	/// Proposes and confirms a week.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <param name="week">The Monday.</param>
	/// <returns>The active plan.</returns>
	private static async Task<MealPlanView> ConfirmAsync(ApiClient client, string week)
	{
		var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{week}/proposals", new { seed = 1 }).ConfigureAwait(false);
		return await client.PostAsync<MealPlanView>($"meals/proposals/{proposal.Id}/confirm", new { expectedVersion = proposal.Version }).ConfigureAwait(false);
	}

	/// <summary>
	/// Compares the meals of the days that are over.
	/// </summary>
	/// <param name="before">The earlier plan.</param>
	/// <param name="after">The later plan.</param>
	/// <param name="today">The current day.</param>
	private static void AssertSamePast(MealPlanView before, MealPlanView after, DateOnly today) =>
		Assert.Equal(
			before.Slots.Where(meal => meal.Date < today).Select(meal => (meal.Date, meal.Kind, meal.State, meal.RecipeId)),
			after.Slots.Where(meal => meal.Date < today).Select(meal => (meal.Date, meal.Kind, meal.State, meal.RecipeId)));

	/// <summary>
	/// Gives the Monday of a coming week.
	/// </summary>
	/// <param name="weeks">How many weeks ahead.</param>
	/// <returns>The date.</returns>
	private static DateOnly Monday(int weeks)
	{
		var today = DateOnly.FromDateTime(DateTime.UtcNow);
		return today.AddDays((7 * weeks) - (((int)today.DayOfWeek + 6) % 7));
	}

	/// <summary>
	/// Writes a date as in a route.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>The text.</returns>
	private static string Format(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	#endregion
}
