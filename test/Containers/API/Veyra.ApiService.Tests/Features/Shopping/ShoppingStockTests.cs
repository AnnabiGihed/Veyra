namespace Veyra.ApiService.Tests.Features.Shopping;

using System.Globalization;
using System.Net;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Pantry;
using Veyra.Application.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that the same food is not counted twice across the pantry, the basket and the meals.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class ShoppingStockTests(PostgresServer server)
{
	#region Pantry And Purchase Tests
	/// <summary>
	/// A pantry amount eaten on Monday does not leave the purchase for Friday free for a meal added later.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_PantryAndPurchaseEaten_AsksTheAddedMeal()
	{
		await using var week = await StockedWeek.StartAsync(server);

		// Stored the day before: on the day of the purchase it would count as the purchase entered by hand.
		week.At(-1);
		await week.StorePantryAsync(500);
		week.At(0);
		week.Plan(0, 500);
		week.Plan(4, 500);
		await week.CreateListAsync();
		await week.CheckAllAsync();
		week.At(1);
		week.Plan(5, 500);

		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}

	/// <summary>
	/// A pantry entry that is deleted no longer counts as what Monday ate.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_PantryEntryDeleted_AsksTheUncoveredMeal()
	{
		await using var week = await StockedWeek.StartAsync(server);
		var entry = await week.StorePantryAsync(500);
		week.Plan(0, 500);
		week.Plan(4, 500);
		await week.CreateListAsync();
		await week.CheckAllAsync();
		await week.DeletePantryAsync(entry);
		week.At(1);

		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}

	/// <summary>
	/// Food that was bought and entered in the pantry by hand counts once.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_PurchaseEnteredByHand_CountsItOnce()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.Plan(4, 500);
		await week.CreateListAsync();
		await week.CheckAllAsync();
		await week.StorePantryAsync(500);
		week.Plan(5, 500);

		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}
	#endregion

	#region Purchase Day Tests
	/// <summary>
	/// A check recorded on Monday and received on Wednesday is a purchase of Monday.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Check_ReceivedLater_KeepsTheDayItWasRecorded()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.Plan(0, 500);
		await week.CreateListAsync();
		week.At(2);
		await week.CheckAllAsync(0);
		week.Plan(4, 500);

		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}

	/// <summary>
	/// Checking a checked line again does not move the day of the purchase.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Check_AlreadyChecked_KeepsTheFirstDay()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.Plan(0, 500);
		await week.CreateListAsync();
		await week.CheckAllAsync();
		week.At(2);
		await week.CheckAllAsync();
		week.Plan(4, 500);

		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}
	#endregion

	#region Past Meal Tests
	/// <summary>
	/// What Monday ate of a purchase does not cover a meal added later; this fails when past meals are not taken into
	/// account.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_LaterMealAfterEatenPurchase_AsksItWhole()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.Plan(0, 500);
		await week.CreateListAsync();
		await week.CheckAllAsync();
		week.At(1);
		week.Plan(6, 300);

		Assert.Equal(300m, await week.AskedAfterRecomputingAsync());
	}
	#endregion

	#region Late Check Tests
	/// <summary>
	/// A check made offline books what the person saw, even when the line asks more by the time it arrives; the rest
	/// stays to buy, and sending it again changes nothing.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Check_ReceivedAfterTheNeedGrew_BooksWhatWasSeen()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.Plan(4, 500);
		await week.CreateListAsync();
		var seen = week.Lines.Single();
		week.Plan(5, 500);
		await week.AskedAfterRecomputingAsync();
		var operationId = Guid.CreateVersion7();

		await week.CheckAsync(seen, operationId);
		await week.CheckAsync(seen, operationId);

		var bought = Assert.Single(week.Lines, line => line.IsChecked);
		Assert.Equal((seen.StableId, 500m), (bought.StableId, bought.ToBuy));
		Assert.Equal(500m, week.Lines.Where(line => !line.IsChecked).Sum(line => line.ToBuy));
		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}

	/// <summary>
	/// A check without the amount the person saw is refused.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Check_WithoutQuantity_IsInvalid()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.Plan(4, 500);
		await week.CreateListAsync();

		await week.AssertCheckWithoutQuantityFailsAsync();
	}
	#endregion

	#region Lowered Line Tests
	/// <summary>
	/// An amount the person lowered forgives the difference they chose, not the need that came afterwards.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_LoweredLineNeedGrows_AsksAllButTheChosenDifference()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.Plan(4, 500);
		await week.CreateListAsync();
		await week.EditAsync(week.Lines.Single(), 400);
		week.Plan(5, 500);

		Assert.Equal(900m, await week.AskedAfterRecomputingAsync());
		await week.CheckAllAsync();
		Assert.Equal(0m, await week.AskedAfterRecomputingAsync());
	}

	/// <summary>
	/// The same holds once the lowered line is bought.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_LoweredLineBoughtThenNeedGrows_AsksAllTheGrowth()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.Plan(4, 500);
		await week.CreateListAsync();
		await week.EditAsync(week.Lines.Single(), 400);
		await week.CheckAllAsync();
		week.Plan(5, 500);

		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}
	#endregion

	#region Before Window Tests
	/// <summary>
	/// Food that meals eat before the first day of the list does not cover the meals of the list.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Create_PantryEatenBeforeTheWindow_AsksTheWindow()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.At(-1);
		await week.StorePantryAsync(500);
		week.At(0);
		week.Plan(0, 500);
		week.Plan(4, 500);

		await week.CreateListAsync(2);

		Assert.Equal(500m, week.Lines.Sum(line => line.ToBuy));
		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}

	/// <summary>
	/// What was eaten between the day the list was made and its first day stays eaten once that day is over.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_DayBeforeTheWindowPassed_KeepsItEaten()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.At(-1);
		await week.StorePantryAsync(500);
		week.At(0);
		week.Plan(0, 500);
		week.Plan(4, 500);
		await week.CreateListAsync(1);
		week.At(1);

		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}

	/// <summary>
	/// A purchase made before the list starts is used up by a meal before it starts.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Regenerate_PurchaseEatenBeforeTheWindow_AsksTheWindow()
	{
		await using var week = await StockedWeek.StartAsync(server);
		week.Plan(4, 500);
		await week.CreateListAsync(2);
		await week.CheckAllAsync();
		week.Plan(1, 500);
		week.At(3);

		Assert.Equal(500m, await week.AskedAfterRecomputingAsync());
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Is one person's coming week of one ingredient, on a clock of its own.
	/// </summary>
	private sealed class StockedWeek : IAsyncDisposable
	{
		#region Fields
		/// <summary>
		/// The host of the test.
		/// </summary>
		private readonly ApiFactory api;

		/// <summary>
		/// The signed-in person.
		/// </summary>
		private readonly ApiClient client;

		/// <summary>
		/// The clock of the host.
		/// </summary>
		private readonly TestClock clock;

		/// <summary>
		/// The meals.
		/// </summary>
		private readonly ScriptedMeals meals;

		/// <summary>
		/// The ingredient.
		/// </summary>
		private readonly Guid ingredientId;

		/// <summary>
		/// The list as last read.
		/// </summary>
		private ShoppingListView? list;
		#endregion

		#region Constructors
		/// <summary>
		/// Initializes a new instance of the <see cref="StockedWeek"/> class.
		/// </summary>
		/// <param name="api">The host.</param>
		/// <param name="client">The person.</param>
		/// <param name="clock">The clock.</param>
		/// <param name="meals">The meals.</param>
		/// <param name="ingredientId">The ingredient.</param>
		private StockedWeek(ApiFactory api, ApiClient client, TestClock clock, ScriptedMeals meals, Guid ingredientId)
		{
			this.api = api;
			this.client = client;
			this.clock = clock;
			this.meals = meals;
			this.ingredientId = ingredientId;
		}
		#endregion

		#region Factory Methods
		/// <summary>
		/// Signs a new person in on the Monday of next week.
		/// </summary>
		/// <param name="server">The database server.</param>
		/// <returns>The week.</returns>
		public static async Task<StockedWeek> StartAsync(PostgresServer server)
		{
			using var staff = await CatalogApi.CreateStaffAsync(server.Api).ConfigureAwait(false);
			var ingredient = await staff.PostAsync<IngredientRecordView>("admin/catalog/ingredients", new
			{
				details = new
				{
					name = new { en = $"Stock {Guid.NewGuid():N}" },
					nutrients = new { kcal = 100 },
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
			var time = new TestClock();
			var scripted = new ScriptedMeals();
			var host = server.CreateApi(time, scripted);
			var person = await CatalogApi.CreatePersonAsync(host, "Meals", "Pantry", "Shopping").ConfigureAwait(false);
			var week = new StockedWeek(host, person, time, scripted, ingredient.Id);
			week.At(0);
			return week;
		}
		#endregion

		#region Public Methods
		/// <summary>
		/// Moves the clock to noon of a day of the week.
		/// </summary>
		/// <param name="day">The day, Monday being 0.</param>
		public void At(int day) => clock.Now = Noon(day);

		/// <summary>
		/// Plans a meal.
		/// </summary>
		/// <param name="day">The day, Monday being 0.</param>
		/// <param name="grams">The amount it uses.</param>
		public void Plan(int day, decimal grams) => meals.Add(ingredientId, Monday().AddDays(day), grams);

		/// <summary>
		/// Adds a pantry entry of the ingredient by hand.
		/// </summary>
		/// <param name="grams">The amount.</param>
		/// <returns>The entry.</returns>
		public async Task<Guid> StorePantryAsync(decimal grams) =>
			(await client.PostAsync<PantryItemView>("pantry/items", new { ingredientId, quantity = grams, unit = "Gram", storage = "Ambient" }).ConfigureAwait(false)).Id;

		/// <summary>
		/// Deletes a pantry entry.
		/// </summary>
		/// <param name="id">The entry.</param>
		/// <returns>A task that completes when it is gone.</returns>
		public async Task DeletePantryAsync(Guid id)
		{
			using var deleted = await client.SendAsync(HttpMethod.Delete, $"pantry/items/{id}").ConfigureAwait(false);
			deleted.EnsureSuccessStatusCode();
		}

		/// <summary>
		/// Gets the lines of the list as last read.
		/// </summary>
		public IReadOnlyList<ShoppingLineView> Lines => list?.Lines ?? [];

		/// <summary>
		/// Makes the list of the week.
		/// </summary>
		/// <param name="firstDay">The first day of the list, Monday being 0.</param>
		/// <returns>A task that completes when it exists.</returns>
		public async Task CreateListAsync(int firstDay = 0)
		{
			var window = new { from = Format(Monday().AddDays(firstDay)), to = Format(Monday().AddDays(6)) };
			list = await client.PostAsync<ShoppingListView>("shopping/lists", window).ConfigureAwait(false);
		}

		/// <summary>
		/// Checks every line, as recorded now or on an earlier day.
		/// </summary>
		/// <param name="recordedDay">The day the check was recorded, when it is not now.</param>
		/// <returns>A task that completes when they are checked.</returns>
		public async Task CheckAllAsync(int? recordedDay = null)
		{
			Assert.NotNull(list);
			foreach (var line in list.Lines.ToList())
			{
				await CheckAsync(line, Guid.CreateVersion7(), recordedDay).ConfigureAwait(false);
			}
		}

		/// <summary>
		/// Checks a line with the amount it showed when the person saw it.
		/// </summary>
		/// <param name="seen">The line as the person saw it.</param>
		/// <param name="operationId">The identifier of the write.</param>
		/// <param name="recordedDay">The day the check was recorded, when it is not now.</param>
		/// <returns>A task that completes when it is checked.</returns>
		public async Task CheckAsync(ShoppingLineView seen, Guid operationId, int? recordedDay = null)
		{
			Assert.NotNull(list);
			var recordedAtUtc = recordedDay is { } day ? Noon(day) : clock.GetUtcNow();
			var check = new { isChecked = true, ingredientId = seen.IngredientId, quantity = seen.ToBuy, packs = seen.Packs, operationId, recordedAtUtc };
			list = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/lines/{seen.StableId}/check", check).ConfigureAwait(false);
		}

		/// <summary>
		/// Checks that a check without an amount is refused.
		/// </summary>
		/// <returns>A task that completes with the check.</returns>
		public async Task AssertCheckWithoutQuantityFailsAsync()
		{
			Assert.NotNull(list);
			var check = new { isChecked = true, ingredientId = list.Lines[0].IngredientId, operationId = Guid.CreateVersion7(), recordedAtUtc = clock.GetUtcNow() };
			var path = $"shopping/lists/{list.Id}/lines/{list.Lines[0].StableId}/check";
			await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Shopping.Line.Invalid", HttpMethod.Post, path, check).ConfigureAwait(false);
		}

		/// <summary>
		/// Changes the amount of a line.
		/// </summary>
		/// <param name="line">The line.</param>
		/// <param name="grams">The amount the person chooses.</param>
		/// <returns>A task that completes when it is changed.</returns>
		public async Task EditAsync(ShoppingLineView line, decimal grams)
		{
			Assert.NotNull(list);
			var edit = new { quantity = grams, expectedVersion = list.Version };
			list = await client.SendAsync<ShoppingListView>(HttpMethod.Put, $"shopping/lists/{list.Id}/lines/{line.StableId}", edit).ConfigureAwait(false);
		}

		/// <summary>
		/// Computes the list again.
		/// </summary>
		/// <returns>What is still to buy.</returns>
		public async Task<decimal> AskedAfterRecomputingAsync()
		{
			Assert.NotNull(list);
			list = await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/regeneration", new { expectedVersion = list.Version }).ConfigureAwait(false);
			return list.Lines.Where(line => !line.IsChecked).Sum(line => line.ToBuy);
		}
		#endregion

		#region IAsyncDisposable Implementation
		/// <inheritdoc />
		public async ValueTask DisposeAsync()
		{
			client.Dispose();
			await api.DisposeAsync().ConfigureAwait(false);
		}
		#endregion

		#region Private Helpers
		/// <summary>
		/// Gives next Monday, after the day the person signed in.
		/// </summary>
		/// <returns>The date.</returns>
		private static DateOnly Monday()
		{
			var today = DateOnly.FromDateTime(DateTime.UtcNow);
			return today.AddDays(7 - (((int)today.DayOfWeek + 6) % 7));
		}

		/// <summary>
		/// Gives noon of a day of that week.
		/// </summary>
		/// <param name="day">The day, Monday being 0.</param>
		/// <returns>The instant.</returns>
		private static DateTimeOffset Noon(int day) => new(Monday().AddDays(day).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

		/// <summary>
		/// Writes a date the way the API reads it.
		/// </summary>
		/// <param name="date">The date.</param>
		/// <returns>The text.</returns>
		private static string Format(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		#endregion
	}
	#endregion
}
