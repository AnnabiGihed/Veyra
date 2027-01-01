namespace Veyra.ApiService.Tests.Features.Hosting;

using Microsoft.EntityFrameworkCore;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that only a development host creates the database schema by itself.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class MigrateOnStartTests(PostgresServer server)
{
	#region Tests
	/// <summary>
	/// Verifies that the setting creates the schema of an empty database in Development and is ignored elsewhere.
	/// </summary>
	/// <param name="environment">The environment.</param>
	/// <param name="isCreated">Whether the schema is expected.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("Development", true)]
	[InlineData("Production", false)]
	public async Task Start_EmptyDatabase_MigratesInDevelopmentOnly(string environment, bool isCreated)
	{
		var connectionString = await server.CreateEmptyDatabaseAsync();
		var settings = ProductionHost.Settings();
		settings["Database:MigrateOnStart"] = "true";
		var api = new ApiFactory(connectionString, settings, environment: environment);
		await using (api)
		{
			using var client = api.CreateClient();

			var context = new VeyraDbContext(new DbContextOptionsBuilder<VeyraDbContext>().UseNpgsql(connectionString).Options);
			await using (context)
			{
				var applied = await context.Database.GetAppliedMigrationsAsync();
				Assert.Equal(isCreated, applied.Any());
			}
		}
	}
	#endregion
}
