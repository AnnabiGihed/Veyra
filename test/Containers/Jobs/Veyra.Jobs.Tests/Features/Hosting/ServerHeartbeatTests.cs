namespace Veyra.Jobs.Tests.Features.Hosting;

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Testcontainers.PostgreSql;
using Veyra.Jobs.Features.Hosting;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the heartbeat that a deployment waits for.
/// </summary>
[Collection(CollectionName)]
public sealed class ServerHeartbeatTests
{
	#region Constants
	/// <summary>
	/// The group of the tests that start a worker host; they run one after another, because Hangfire holds its storage
	/// process-wide.
	/// </summary>
	public const string CollectionName = "Worker host";

	/// <summary>
	/// The PostgreSQL image the worker's test container runs.
	/// </summary>
	private const string Image = "postgres:17-alpine";

	/// <summary>
	/// The most times the row is looked for, half a second apart.
	/// </summary>
	private const int Attempts = 60;
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that the server registers under the configured name with two workers.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_ServerNameSet_HeartbeatCarriesTheName()
	{
		await using var container = new PostgreSqlBuilder(Image).Build();
		await container.StartAsync();
		var context = new VeyraDbContext(new DbContextOptionsBuilder<VeyraDbContext>().UseNpgsql(container.GetConnectionString()).Options);
		await using (context)
		{
			await context.Database.MigrateAsync();
		}

		var builder = Host.CreateApplicationBuilder();
		builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
		{
			["ConnectionStrings:Veyra"] = container.GetConnectionString(),
			[JobsHostExtensions.ServerNameSetting] = "jobs-sha-test",
		});
		builder.AddVeyraJobs();
		using var host = builder.Build();

		await host.StartAsync();
		var server = await WaitForServerAsync(container.GetConnectionString());
		await host.StopAsync();

		Assert.StartsWith("jobs-sha-test:", server.Id, StringComparison.Ordinal);
		Assert.Equal(2, JsonElement.Parse(server.Data).GetProperty("WorkerCount").GetInt32());
	}
	#endregion

	#region Test Infrastructure
	/// <summary>
	/// Waits until a server with a heartbeat is stored.
	/// </summary>
	/// <param name="connectionString">The database.</param>
	/// <returns>The identifier and the description of the server.</returns>
	private static async Task<(string Id, string Data)> WaitForServerAsync(string connectionString)
	{
		var source = NpgsqlDataSource.Create(connectionString);
		await using (source.ConfigureAwait(false))
		{
			for (var round = 0; round < Attempts; round++)
			{
				var command = source.CreateCommand("SELECT id, data::text FROM hangfire.server WHERE lastheartbeat IS NOT NULL");
				await using (command.ConfigureAwait(false))
				{
					var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
					await using (reader.ConfigureAwait(false))
					{
						if (await reader.ReadAsync().ConfigureAwait(false))
						{
							return (reader.GetString(0), reader.GetString(1));
						}
					}
				}

				await Task.Delay(TimeSpan.FromMilliseconds(500)).ConfigureAwait(false);
			}
		}

		throw new InvalidOperationException("No server sent a heartbeat.");
	}
	#endregion
}
