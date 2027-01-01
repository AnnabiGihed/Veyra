namespace Veyra.Jobs.Tests.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Domain.Shared;
using Testcontainers.PostgreSql;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Retail;
using Veyra.Jobs.Features.Hosting;
using Veyra.Jobs.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that an import run always ends in a true state and that bad input does not stop it.
/// </summary>
public sealed class ImportRunTests : IAsyncLifetime
{
	#region Constants
	/// <summary>
	/// The PostgreSQL image the import test container runs.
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
		var context = CreateContext();
		await using (context.ConfigureAwait(false))
		{
			await context.Database.MigrateAsync().ConfigureAwait(false);
			context.Add(Product.Create(new ProductDetails(null, "Test", Barcode, 500, QuantityUnit.Gram, null, default, "Test")).Value);
			await context.SaveChangesAsync().ConfigureAwait(false);
		}
	}

	/// <inheritdoc />
	public Task DisposeAsync() => container.DisposeAsync().AsTask();
	#endregion

	#region Grant Tests
	/// <summary>
	/// Verifies that an import without an approved grant is refused and recorded as a failed run.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_WithoutGrant_IsRefusedAndRecorded()
	{
		using var host = Build(new ScriptedPriceSource(_ => Task.CompletedTask));

		var result = await ImportAsync(host);

		Assert.Equal(RetailErrors.ImportNotGranted, result.Error);
		var run = Assert.Single(await RunsAsync());
		Assert.Equal((ImportState.Failed, RetailErrors.ImportNotGranted.Code), (run.State, run.FailureCode));
	}
	#endregion

	#region Store Tests
	/// <summary>
	/// Verifies that a price reaches the store an earlier import added under its former key, instead of a second store.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_StoreKnownByItsFormerKey_IsNotAddedAgain()
	{
		await GrantAsync();
		using var first = Build(new ScriptedPriceSource(_ => Task.CompletedTask, ScriptedPriceSource.Price("1", Barcode)));
		await ImportAsync(first);
		var renamed = ScriptedPriceSource.Price("2", Barcode);
		using var second = Build(new ScriptedPriceSource(
			_ => Task.CompletedTask,
			renamed with { Store = renamed.Store with { ExternalKey = "osm:way/1", FormerKey = renamed.Store.ExternalKey } }));

		var result = await ImportAsync(second);

		Assert.Equal((ImportState.Succeeded, 1), (result.Value.State, result.Value.Accepted));
		var context = CreateContext();
		await using (context)
		{
			Assert.Equal("fixed:1", (await context.Set<Store>().SingleAsync()).ExternalKey);
		}
	}
	#endregion

	#region Failure Tests
	/// <summary>
	/// Verifies that a row with text the database cannot hold is counted as malformed and the rest is imported.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_UnstorableText_CountsTheRowAndContinues()
	{
		await GrantAsync();
		using var host = Build(new ScriptedPriceSource(
			_ => Task.CompletedTask,
			ScriptedPriceSource.Price("1", Barcode, "Bad\0name"),
			ScriptedPriceSource.Price("2", Barcode, "Half\ud800"),
			ScriptedPriceSource.Price("3", Barcode, new string('n', 121)),
			ScriptedPriceSource.Price("4", Barcode)));

		var result = await ImportAsync(host);

		Assert.Equal((ImportState.Succeeded, 1, 3), (result.Value.State, result.Value.Accepted, result.Value.Quarantined));
	}

	/// <summary>
	/// Verifies that a failed run can be retried with success.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_SourceFailsOnce_SucceedsOnRetry()
	{
		await GrantAsync();
		var calls = 0;
		using var host = Build(new ScriptedPriceSource(
			_ => ++calls == 1 ? throw new HttpRequestException("Down.") : Task.CompletedTask,
			ScriptedPriceSource.Price("1", Barcode)));

		var first = await ImportAsync(host);
		var second = await ImportAsync(host);

		Assert.Equal((ImportState.Failed, RetailErrors.SourceUnreachable.Code), (first.Value.State, first.Value.FailureCode));
		Assert.Equal((ImportState.Succeeded, 1, 2), (second.Value.State, second.Value.Accepted, second.Value.Attempt));
	}

	/// <summary>
	/// Verifies that a cancelled import ends its run as failed and stays cancelled for the caller.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_Cancelled_ClosesTheRun()
	{
		await GrantAsync();
		using var source = new CancellationTokenSource();
		using var host = Build(new ScriptedPriceSource(async token =>
		{
			await source.CancelAsync().ConfigureAwait(false);
			token.ThrowIfCancellationRequested();
		}));

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ImportAsync(host, source.Token));

		var run = Assert.Single(await RunsAsync());
		Assert.Equal((ImportState.Failed, RetailErrors.ImportInterrupted.Code), (run.State, run.FailureCode));
	}

	/// <summary>
	/// Verifies that a write the database refuses leaves a failed run, not a running one.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_WriteRefused_ClosesTheRun()
	{
		await GrantAsync();
		using var host = Build(new ScriptedPriceSource(
			async token =>
			{
				// Another writer takes the store after the import looked the stores up, so its insert is refused.
				var context = CreateContext();
				await using (context.ConfigureAwait(false))
				{
					var details = new StoreDetails(Chain.ColruytId.Value, "Taken", "Brussels", 50, 4, [], null, false);
					context.Add(Store.Create(details, "fixed:1").Value);
					await context.SaveChangesAsync(token).ConfigureAwait(false);
				}
			},
			ScriptedPriceSource.Price("1", Barcode)));

		var result = await ImportAsync(host);

		Assert.Equal(ImportState.Failed, result.Value.State);
		Assert.Equal(ImportState.Failed, Assert.Single(await RunsAsync()).State);
	}

	/// <summary>
	/// Verifies that a run that cannot be closed does not hide what interrupted the import.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_ClosingFailsToo_ReportsTheFirstFailure()
	{
		await GrantAsync();
		var interruption = new InvalidOperationException("First.");
		using var host = Build(new ScriptedPriceSource(async token =>
		{
			await container.StopAsync(token).ConfigureAwait(false);
			throw interruption;
		}));

		var reported = await Assert.ThrowsAsync<InvalidOperationException>(() => ImportAsync(host));

		Assert.Same(interruption, reported);
		Assert.True(reported.Data.Contains(PriceImporter.CloseFailureKey));
	}
	#endregion

	#region Concurrency Tests
	/// <summary>
	/// Verifies that a source that is being imported cannot be imported a second time.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_SourceAlreadyRunning_IsRefused()
	{
		await GrantAsync();
		await AddRunAsync(ImportRun.Start(FixedPriceSource.SourceName, "BE", 1, DateTimeOffset.UtcNow.AddMinutes(-5)));
		using var host = Build(new ScriptedPriceSource(_ => Task.CompletedTask));

		var result = await ImportAsync(host);

		Assert.Equal(RetailErrors.ImportAlreadyRunning, result.Error);
		Assert.Single(await RunsAsync());
	}

	/// <summary>
	/// Verifies that a run left running for two hours counts as failed and no longer blocks its source.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Import_AbandonedRun_IsFailedAndReplaced()
	{
		await GrantAsync();
		await AddRunAsync(ImportRun.Start(FixedPriceSource.SourceName, "BE", 1, DateTimeOffset.UtcNow.AddHours(-3)));
		using var host = Build(new ScriptedPriceSource(_ => Task.CompletedTask));

		var result = await ImportAsync(host);

		Assert.Equal(ImportState.Succeeded, result.Value.State);
		Assert.Equal([ImportState.Failed, ImportState.Succeeded], (await RunsAsync()).Select(run => run.State));
	}

	/// <summary>
	/// Verifies that the jobs host runs an import that was asked for.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task PendingJob_QueuedRun_IsImported()
	{
		await GrantAsync();
		await AddRunAsync(ImportRun.Queue(FixedPriceSource.SourceName, "BE", 2, DateTimeOffset.UtcNow));
		using var host = Build(new ScriptedPriceSource(_ => Task.CompletedTask, ScriptedPriceSource.Price("1", Barcode)));

		var scope = host.Services.CreateAsyncScope();
		await using (scope)
		{
			await scope.ServiceProvider.GetRequiredService<PendingImportJob>().RunAsync(CancellationToken.None);
		}

		var run = Assert.Single(await RunsAsync());
		Assert.Equal((ImportState.Succeeded, 1), (run.State, run.Accepted));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Runs one import in a scope of its own.
	/// </summary>
	/// <param name="host">The host.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer of the command.</returns>
	private static async Task<Result<ImportRunView>> ImportAsync(IHost host, CancellationToken cancellationToken = default)
	{
		var scope = host.Services.CreateAsyncScope();
		await using (scope.ConfigureAwait(false))
		{
			var sender = scope.ServiceProvider.GetRequiredService<ISender>();
			return await sender.Send(new ImportPricesCommand(FixedPriceSource.SourceName, "BE"), cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Opens the test database.
	/// </summary>
	/// <returns>The context.</returns>
	private VeyraDbContext CreateContext() =>
		new(new DbContextOptionsBuilder<VeyraDbContext>().UseNpgsql(container.GetConnectionString()).Options);

	/// <summary>
	/// Approves the grant of the test source.
	/// </summary>
	/// <returns>A task that completes when the use of the price source is granted.</returns>
	private async Task GrantAsync()
	{
		var context = CreateContext();
		await using (context.ConfigureAwait(false))
		{
			var grant = SourceGrant.Create(FixedPriceSource.SourceName);
			grant.Decide(new GrantDetails(RightsStatus.Approved, "Test", null, null));
			context.Add(grant);
			await context.SaveChangesAsync().ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Stores a run as an earlier process left it.
	/// </summary>
	/// <param name="run">The run.</param>
	/// <returns>A task that completes when the import run is stored.</returns>
	private async Task AddRunAsync(ImportRun run)
	{
		var context = CreateContext();
		await using (context.ConfigureAwait(false))
		{
			context.Add(run);
			await context.SaveChangesAsync().ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Reads every run, oldest first.
	/// </summary>
	/// <returns>The runs.</returns>
	private async Task<List<ImportRun>> RunsAsync()
	{
		var context = CreateContext();
		await using (context.ConfigureAwait(false))
		{
			return await context.Set<ImportRun>().OrderBy(run => run.StartedAtUtc).ToListAsync().ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Composes the worker over the test database with one price source.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <returns>The host.</returns>
	private IHost Build(IPriceSource source)
	{
		var builder = Host.CreateApplicationBuilder();
		builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
		{
			["ConnectionStrings:Veyra"] = container.GetConnectionString(),
		});
		builder.AddVeyraJobs();
		builder.Services.RemoveAll<IPriceSource>();
		builder.Services.AddSingleton(source);
		return builder.Build();
	}
	#endregion
}
