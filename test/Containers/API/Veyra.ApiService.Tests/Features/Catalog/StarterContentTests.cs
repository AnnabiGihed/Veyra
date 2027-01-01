namespace Veyra.ApiService.Tests.Features.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Veyra.ApiService.Features.Catalog;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Catalog.Seed;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that a start adds the missing starter content and leaves what staff changed alone.
/// </summary>
/// <param name="server">The shared database server.</param>
[Collection(ApiGroup.Name)]
public sealed class StarterContentTests(PostgresServer server)
{
	#region Tests
	/// <summary>
	/// A new database gets everything, and a second start adds nothing.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_Twice_AddsEverythingOnce()
	{
		var connectionString = await CreateDatabaseAsync();
		await StartAsync(connectionString);
		var first = await CountAsync(connectionString);

		await StartAsync(connectionString);

		var sample = Sample();
		Assert.Equal((sample.Ingredients.Count, sample.Recipes.Count, sample.Foods.Count, sample.Products.Count, sample.Grants.Count), first);
		Assert.Equal(first, await CountAsync(connectionString));
	}

	/// <summary>
	/// Every shipped shop is offered once; a shop staff added at the same place stands in for it, and what staff
	/// corrected on a shipped one stays.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_ShopsOfStaff_AreKeptAndNotRepeated()
	{
		var connectionString = await CreateDatabaseAsync();
		var shipped = server.Api.Services.GetRequiredService<ICatalogSampleSource>().ReadStores();
		var own = Store.Create(shipped[0].Details with { Name = "Own shop" }, null).Value;
		var before = Context(connectionString);
		await using (before)
		{
			before.Add(own);
			await before.SaveChangesAsync();
		}

		await StartAsync(connectionString);
		var change = Context(connectionString);
		await using (change)
		{
			var corrected = await change.Set<Store>().SingleAsync(store => store.ExternalKey == shipped[1].ExternalKey);
			Assert.True(corrected.Update(shipped[1].Details with { Name = "Corrected shop" }).IsSuccess);
			await change.SaveChangesAsync();
		}

		await StartAsync(connectionString);

		var check = Context(connectionString);
		await using (check)
		{
			Assert.Equal(shipped.Count, await check.Set<Store>().CountAsync());
			Assert.False(await check.Set<Store>().AnyAsync(store => store.ExternalKey == shipped[0].ExternalKey));
			Assert.Equal("Corrected shop", (await check.Set<Store>().SingleAsync(store => store.ExternalKey == shipped[1].ExternalKey)).Name);
		}
	}

	/// <summary>
	/// What staff renamed, withdrew or refused stays that way.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_AfterStaffChanges_KeepsThem()
	{
		var connectionString = await CreateDatabaseAsync();
		await StartAsync(connectionString);
		var change = Context(connectionString);
		await using (change)
		{
			var oats = (await change.Set<Ingredient>().ToListAsync()).Single(item => string.Equals(item.Details.Name.En, "Rolled oats", StringComparison.Ordinal));
			Assert.True(oats.Update(oats.Details with { Name = new LocalizedText("Porridge oats") }).IsSuccess);
			Assert.True((await change.Set<Recipe>().FirstAsync()).Withdraw().IsSuccess);
			Assert.True((await change.Set<SourceGrant>().SingleAsync()).Decide(new GrantDetails(RightsStatus.Refused, null, null, null)).IsSuccess);
			await change.SaveChangesAsync();
		}

		await StartAsync(connectionString);

		var check = Context(connectionString);
		await using (check)
		{
			Assert.Equal(Sample().Ingredients.Count, await check.Set<Ingredient>().CountAsync());
			Assert.Equal(1, await check.Set<Recipe>().CountAsync(recipe => recipe.Status == CatalogStatus.Withdrawn));
			Assert.Equal(RightsStatus.Refused, (await check.Set<SourceGrant>().SingleAsync()).Rights);
		}
	}

	/// <summary>
	/// A shipped pack whose barcode staff corrected is kept, and a pack that is missing is still added.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_CorrectedBarcode_StillAddsMissingProducts()
	{
		var connectionString = await CreateDatabaseAsync();
		await StartAsync(connectionString);
		var change = Context(connectionString);
		await using (change)
		{
			var packs = await change.Set<Product>().OrderBy(product => product.Barcode).Take(2).ToListAsync();
			var shipped = Sample().Products.Single(item => string.Equals(item.Details.Barcode, packs[0].Barcode, StringComparison.Ordinal)).Details;
			Assert.True(packs[0].Update(shipped with { Barcode = null, IngredientId = packs[0].IngredientId }).IsSuccess);
			change.Remove(packs[1]);
			await change.SaveChangesAsync();
		}

		await StartAsync(connectionString);

		var check = Context(connectionString);
		await using (check)
		{
			Assert.Equal(Sample().Products.Count, await check.Set<Product>().CountAsync());
			Assert.Equal(1, await check.Set<Product>().CountAsync(product => product.Barcode == null));
		}
	}

	/// <summary>
	/// An ingredient staff entered themselves is used instead of adding it again, and a recipe whose ingredient is not
	/// offered is left out while the others are added.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_StaffDraftOfAnIngredient_LeavesOutItsRecipesOnly()
	{
		var connectionString = await CreateDatabaseAsync();
		var sample = Sample();
		var oats = sample.Ingredients.Single(item => string.Equals(item.Key, "oats", StringComparison.Ordinal));
		var own = Ingredient.Create(oats.Details).Value;
		var before = Context(connectionString);
		await using (before)
		{
			before.Add(own);
			await before.SaveChangesAsync();
		}

		await StartAsync(connectionString);

		var withOats = sample.Recipes.Count(recipe => recipe.Lines.Any(line => line.Substitutes.Prepend(line.Ingredient).Contains("oats", StringComparer.Ordinal)));
		var check = Context(connectionString);
		await using (check)
		{
			Assert.Equal(sample.Ingredients.Count, await check.Set<Ingredient>().CountAsync());
			Assert.Equal(sample.Recipes.Count - withOats, await check.Set<Recipe>().CountAsync());
			Assert.True(await check.Set<Product>().AnyAsync(product => product.IngredientId == own.Id.Value));
		}
	}

	/// <summary>
	/// A database without tables is reported and does not stop the host.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_WithoutTables_KeepsTheHostRunning()
	{
		var api = new ApiFactory(await server.CreateEmptyDatabaseAsync());
		await using (api)
		{
			await SeedingOf(api);

			using var client = api.CreateClient();
			using var response = await client.GetAsync(new Uri("health/live", UriKind.Relative));
			Assert.True(response.IsSuccessStatusCode);
		}
	}

	/// <summary>
	/// A host without the setting adds nothing.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_SettingOff_HasNoSeeding()
	{
		var api = server.CreateApi(new Dictionary<string, string?>(StringComparer.Ordinal) { [CatalogSeedingService.SettingName] = "false" });
		await using (api)
		{
			Assert.Empty(api.Services.GetServices<IHostedService>().OfType<CatalogSeedingService>());
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the shipped content.
	/// </summary>
	/// <returns>The content.</returns>
	private SampleCatalog Sample() => server.Api.Services.GetRequiredService<ICatalogSampleSource>().Read();

	/// <summary>
	/// Creates a migrated database of its own, because the shared one is already filled.
	/// </summary>
	/// <returns>Its connection string.</returns>
	private async Task<string> CreateDatabaseAsync()
	{
		var connectionString = await server.CreateEmptyDatabaseAsync().ConfigureAwait(false);
		var context = Context(connectionString);
		await using (context.ConfigureAwait(false))
		{
			await context.Database.MigrateAsync().ConfigureAwait(false);
		}

		return connectionString;
	}

	/// <summary>
	/// Starts the host, waits for the starter content and stops it.
	/// </summary>
	/// <param name="connectionString">The database.</param>
	/// <returns>A task that completes when the host stopped.</returns>
	private static async Task StartAsync(string connectionString)
	{
		var api = new ApiFactory(connectionString);
		await using (api.ConfigureAwait(false))
		{
			await SeedingOf(api).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Gets the running work of the seeding service.
	/// </summary>
	/// <param name="api">The host.</param>
	/// <returns>The work.</returns>
	private static Task SeedingOf(ApiFactory api) =>
		api.Services.GetServices<IHostedService>().OfType<CatalogSeedingService>().Single().ExecuteTask!; // The host is started, so the task exists.

	/// <summary>
	/// Counts what is stored.
	/// </summary>
	/// <param name="connectionString">The database.</param>
	/// <returns>The counts of ingredients, recipes, foods, packs and decisions.</returns>
	private static async Task<(int Ingredients, int Recipes, int Foods, int Products, int Grants)> CountAsync(string connectionString)
	{
		var context = Context(connectionString);
		await using (context.ConfigureAwait(false))
		{
			return (
				await context.Set<Ingredient>().CountAsync(item => item.Status == CatalogStatus.Published).ConfigureAwait(false),
				await context.Set<Recipe>().CountAsync(item => item.Status == CatalogStatus.Published).ConfigureAwait(false),
				await context.Set<Food>().CountAsync(item => item.Status == CatalogStatus.Published).ConfigureAwait(false),
				await context.Set<Product>().CountAsync().ConfigureAwait(false),
				await context.Set<SourceGrant>().CountAsync(item => item.Rights == RightsStatus.Approved).ConfigureAwait(false));
		}
	}

	/// <summary>
	/// Opens a database.
	/// </summary>
	/// <param name="connectionString">The database.</param>
	/// <returns>The context.</returns>
	private static VeyraDbContext Context(string connectionString) =>
		new(new DbContextOptionsBuilder<VeyraDbContext>().UseNpgsql(connectionString).Options);
	#endregion
}
