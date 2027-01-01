namespace Veyra.Jobs.Tests.Features;

using Hangfire;
using Hangfire.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Testcontainers.PostgreSql;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Retail;
using Veyra.Jobs.Features.Hosting;
using Veyra.Jobs.Features.Operations;
using Veyra.Jobs.Features.Retail;
using Veyra.Jobs.Tests.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Accounts;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the composed worker against PostgreSQL: its schedules, the cleanup and repeated imports.
/// </summary>
public sealed class JobsHostTests : IAsyncLifetime
{
	#region Constants
	/// <summary>
	/// The PostgreSQL image the worker's test container runs.
	/// </summary>
	private const string Image = "postgres:17-alpine";

	/// <summary>
	/// The barcode of the known product.
	/// </summary>
	private const string Barcode = "5400000000010";
	#endregion

	#region Fields
	/// <summary>
	/// The database.
	/// </summary>
	private readonly PostgreSqlContainer container = new PostgreSqlBuilder(Image).Build();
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
	}

	/// <inheritdoc />
	public Task DisposeAsync() => container.DisposeAsync().AsTask();
	#endregion

	#region Tests
	/// <summary>
	/// The started worker keeps its four schedules in PostgreSQL.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_WorkerHost_RegistersTheSchedules()
	{
		using var host = Build();

		await host.StartAsync();

		using var connection = host.Services.GetRequiredService<JobStorage>().GetConnection();
		Assert.Equal(4, connection.GetRecurringJobs().Count);
		await host.StopAsync();
	}

	/// <summary>
	/// Importing the same prices again adds nothing and does not renew them.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_Twice_AddsNothingAndKeepsFreshness()
	{
		using var host = Build();
		var scope = host.Services.CreateAsyncScope();
		await using (scope)
		{
			var context = scope.ServiceProvider.GetRequiredService<VeyraDbContext>();
			var grant = SourceGrant.Create(FixedPriceSource.SourceName);
			grant.Decide(new GrantDetails(RightsStatus.Approved, "Test", null, null));
			context.Add(grant);
			context.Add(Product.Create(new ProductDetails(null, "Test", Barcode, 500, QuantityUnit.Gram, null, default, "Test")).Value);
			await context.SaveChangesAsync();
		}

		await RunImportAsync(host);
		var first = await ReadObservationAsync(host);
		await RunImportAsync(host);
		var second = await ReadObservationAsync(host);

		Assert.Equal(ObservationStatus.Accepted, first.Status);
		Assert.Equal((first.Id, first.ObservedAtUtc, first.ImportedAtUtc), (second.Id, second.ObservedAtUtc, second.ImportedAtUtc));
		var after = host.Services.CreateAsyncScope();
		await using (after)
		{
			var runs = await after.ServiceProvider.GetRequiredService<VeyraDbContext>().Set<ImportRun>()
				.OrderBy(run => run.StartedAtUtc)
				.ToListAsync();
			Assert.Equal([(1, 0), (0, 1)], runs.Select(run => (run.Accepted, run.Known)));
		}
	}

	/// <summary>
	/// Expired challenges are removed and live ones stay.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Cleanup_ExpiredRecords_AreRemoved()
	{
		using var host = Build();
		var scope = host.Services.CreateAsyncScope();
		await using (scope)
		{
			var context = scope.ServiceProvider.GetRequiredService<VeyraDbContext>();
			context.Add(new SignInChallengeRow("expired", DateTimeOffset.UtcNow.AddMinutes(-1)));
			context.Add(new SignInChallengeRow("live", DateTimeOffset.UtcNow.AddMinutes(10)));
			await context.SaveChangesAsync();

			await scope.ServiceProvider.GetRequiredService<RetentionCleanupJob>().RunAsync(CancellationToken.None);

			Assert.Equal("live", (await context.Set<SignInChallengeRow>().AsNoTracking().SingleAsync()).NonceHash);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Runs the daily import in a scope of its own.
	/// </summary>
	/// <param name="host">The host.</param>
	/// <returns>A task that completes when the import job has run.</returns>
	private static async Task RunImportAsync(IHost host)
	{
		var scope = host.Services.CreateAsyncScope();
		await using (scope.ConfigureAwait(false))
		{
			await scope.ServiceProvider.GetRequiredService<PriceImportJob>().RunAsync(SourceCadence.Daily, CancellationToken.None).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Reads the only stored observation.
	/// </summary>
	/// <param name="host">The host.</param>
	/// <returns>The observation.</returns>
	private static async Task<PriceObservation> ReadObservationAsync(IHost host)
	{
		var scope = host.Services.CreateAsyncScope();
		await using (scope.ConfigureAwait(false))
		{
			return await scope.ServiceProvider.GetRequiredService<VeyraDbContext>().Set<PriceObservation>()
				.AsNoTracking()
				.SingleAsync()
				.ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Composes the worker over the test database with a fixed price source.
	/// </summary>
	/// <returns>The host.</returns>
	private IHost Build()
	{
		var builder = Host.CreateApplicationBuilder();
		builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
		{
			["ConnectionStrings:Veyra"] = container.GetConnectionString(),
		});
		builder.AddVeyraJobs();
		builder.Services.RemoveAll<IPriceSource>();
		builder.Services.AddSingleton<IPriceSource>(FixedPriceSource.For(Barcode));
		return builder.Build();
	}
	#endregion
}
