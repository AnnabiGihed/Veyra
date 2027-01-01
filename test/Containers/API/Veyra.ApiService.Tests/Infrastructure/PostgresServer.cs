namespace Veyra.ApiService.Tests.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Testcontainers.PostgreSql;
using Veyra.ApiService.Features.Catalog;
using Veyra.Application.Features.Shopping;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts one throw-away PostgreSQL server with the real migrations and one API host on it. Tests share both
///               and stay apart through their own accounts.
/// </summary>
public sealed class PostgresServer : IAsyncLifetime
{
	#region Constants
	/// <summary>
	/// The image, the same major version as the local AppHost.
	/// </summary>
	private const string Image = "postgres:17-alpine";
	#endregion

	#region Fields
	/// <summary>
	/// The container of the server.
	/// </summary>
	private readonly PostgreSqlContainer container = new PostgreSqlBuilder(Image).Build();
	#endregion

	#region Properties
	/// <summary>
	/// Gets the API host, available once the server started.
	/// </summary>
	internal ApiFactory Api { get; private set; } = new(string.Empty);
	#endregion

	#region Internal Methods
	/// <summary>
	/// Creates another host on the same database.
	/// </summary>
	/// <param name="settings">Settings that replace those of the shared host.</param>
	/// <returns>The host, which the test disposes.</returns>
	internal ApiFactory CreateApi(IReadOnlyDictionary<string, string?> settings) => new(container.GetConnectionString(), settings);

	/// <summary>
	/// Creates another host on the same database with its own clock.
	/// </summary>
	/// <param name="clock">The clock of the host.</param>
	/// <returns>The host, which the test disposes.</returns>
	internal ApiFactory CreateApi(TimeProvider clock) => new(container.GetConnectionString(), clock: clock);

	/// <summary>
	/// Creates another host on the same database with its own clock and meal needs.
	/// </summary>
	/// <param name="clock">The clock of the host.</param>
	/// <param name="meals">The meal needs.</param>
	/// <returns>The host, which the test disposes.</returns>
	internal ApiFactory CreateApi(TimeProvider clock, IMealDemandReader meals) => new(container.GetConnectionString(), clock: clock, meals: meals);

	/// <summary>
	/// Creates a database without any schema.
	/// </summary>
	/// <returns>Its connection string.</returns>
	internal async Task<string> CreateEmptyDatabaseAsync()
	{
		var name = $"empty_{Guid.NewGuid():N}";
		await container.ExecScriptAsync($"CREATE DATABASE {name};").ConfigureAwait(false);
		return new NpgsqlConnectionStringBuilder(container.GetConnectionString()) { Database = name }.ConnectionString;
	}

	/// <summary>
	/// Opens a context to look at stored rows directly.
	/// </summary>
	/// <returns>The context, which the test disposes.</returns>
	internal VeyraDbContext CreateContext() =>
		new(new DbContextOptionsBuilder<VeyraDbContext>().UseNpgsql(container.GetConnectionString()).Options);
	#endregion

	#region IAsyncLifetime Implementation
	/// <inheritdoc />
	public async Task InitializeAsync()
	{
		await container.StartAsync().ConfigureAwait(false);
		var options = new DbContextOptionsBuilder<VeyraDbContext>().UseNpgsql(container.GetConnectionString()).Options;
		var context = new VeyraDbContext(options);
		await using (context.ConfigureAwait(false))
		{
			await context.Database.MigrateAsync().ConfigureAwait(false);
		}

		await Api.DisposeAsync().ConfigureAwait(false);
		Api = new ApiFactory(container.GetConnectionString());

		// The starter content is added in the background, and many tests plan meals with it.
		await Api.Services.GetServices<IHostedService>().OfType<CatalogSeedingService>().Single().ExecuteTask!.ConfigureAwait(false); // The host is started, so the task exists.
	}

	/// <inheritdoc />
	public async Task DisposeAsync()
	{
		await Api.DisposeAsync().ConfigureAwait(false);
		await container.DisposeAsync().ConfigureAwait(false);
	}
	#endregion
}
