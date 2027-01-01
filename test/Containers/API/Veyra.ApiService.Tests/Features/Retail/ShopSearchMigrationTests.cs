namespace Veyra.ApiService.Tests.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that the migration that added the search text fills it for stores that existed before, with the
///               same rule as the domain.
/// </summary>
/// <param name="server">The shared database server.</param>
[Collection(ApiGroup.Name)]
public sealed class ShopSearchMigrationTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The migration before the one that is checked.
	/// </summary>
	private const string Before = "20261231173220_Initial";
	#endregion

	#region Tests
	/// <summary>
	/// A store written before the migration is found by the words the domain would give it.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Migrate_ExistingStore_GetsTheSearchTextOfTheDomain()
	{
		const string Name = "Épicerie  d'Été";
		const string Address = "Rue Sint-Gillis 12, 4000 Liège";
		var options = new DbContextOptionsBuilder<VeyraDbContext>().UseNpgsql(await server.CreateEmptyDatabaseAsync()).Options;
		var context = new VeyraDbContext(options);
		await using (context)
		{
			await context.GetService<IMigrator>().MigrateAsync(Before);
			await context.Database.ExecuteSqlAsync(
				$"""
				INSERT INTO retail.stores ("Id", "ChainId", "Name", "Address", "Latitude", "Longitude", "Hours", "IsVerified", "Version")
				VALUES ({Guid.NewGuid()}, {Chain.ColruytId.Value}, {Name}, {Address}, 50.6, 5.5, '[]', true, 1)
				""");

			await context.Database.MigrateAsync();

			Assert.Equal(StoreSearchText.From($"{Name} {Address}"), (await context.Set<Store>().SingleAsync()).SearchText);
		}
	}
	#endregion
}
