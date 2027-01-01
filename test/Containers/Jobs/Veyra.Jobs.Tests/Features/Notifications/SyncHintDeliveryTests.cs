namespace Veyra.Jobs.Tests.Features.Notifications;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Infrastructure.Abstraction.Outbox.Models;
using Pivot.Framework.Infrastructure.Abstraction.Outbox.Processor;
using Testcontainers.PostgreSql;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Scheduling;
using Veyra.Jobs.Features.Hosting;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the way of a confirmation through the outbox to the sync hint on PostgreSQL.
/// </summary>
[Collection(Hosting.ServerHeartbeatTests.CollectionName)]
public sealed class SyncHintDeliveryTests : IAsyncLifetime
{
	#region Constants
	/// <summary>
	/// The PostgreSQL image the outbox test container runs.
	/// </summary>
	private const string Image = "postgres:17-alpine";

	/// <summary>
	/// The most times the outcome is looked for, half a second apart.
	/// </summary>
	private const int Attempts = 60;
	#endregion

	#region Fields
	/// <summary>
	/// The database of this test.
	/// </summary>
	private readonly PostgreSqlContainer container = new PostgreSqlBuilder(Image).Build();
	#endregion

	#region IAsyncLifetime Implementation
	/// <summary>
	/// Starts and migrates the database.
	/// </summary>
	/// <returns>A task that completes when the database container runs.</returns>
	public async Task InitializeAsync()
	{
		await container.StartAsync().ConfigureAwait(false);
		var context = CreateContext();
		await using (context.ConfigureAwait(false))
		{
			await context.Database.MigrateAsync().ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Removes the database.
	/// </summary>
	/// <returns>A task that completes when the database container is gone.</returns>
	public Task DisposeAsync() => container.DisposeAsync().AsTask();
	#endregion

	#region Delivery Tests
	/// <summary>
	/// Verifies that a confirmed plan is queued, drained once and recorded as skipped while push is off.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Confirmation_QueuedEvent_IsDeliveredOnce()
	{
		using var host = Build();
		await ConfirmForDeviceAsync(host);

		await host.StartAsync();
		var attempts = await WaitForAttemptsAsync();
		await host.StopAsync();

		// A drain of our own shows that nothing is left to send, without waiting for another polling round.
		var scope = host.Services.CreateAsyncScope();
		await using (scope)
		{
			var drained = await scope.ServiceProvider.GetRequiredService<IOutboxProcessor<VeyraDbContext>>()
				.ProcessOutboxMessagesAsync(CancellationToken.None);
			Assert.True(drained.IsSuccess);
		}

		var attempt = Assert.Single(attempts);
		Assert.Equal(PushOutcome.Skipped, attempt.Outcome);
		var context = CreateContext();
		await using (context)
		{
			Assert.Single(await context.Set<PushAttempt>().ToListAsync());
			Assert.All(await context.Set<OutboxMessage>().ToListAsync(), message => Assert.True(message.Processed));
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Saves an account with a signed-in device and a newly confirmed plan in one unit of work.
	/// </summary>
	/// <param name="host">The host.</param>
	/// <returns>A task that completes when the plan is confirmed for a registered device.</returns>
	private static async Task ConfirmForDeviceAsync(IHost host)
	{
		var scope = host.Services.CreateAsyncScope();
		await using (scope.ConfigureAwait(false))
		{
			var context = scope.ServiceProvider.GetRequiredService<VeyraDbContext>();
			var now = DateTimeOffset.UtcNow;
			var account = Account.Create("issuer", "subject", now);
			var session = account.StartSession("hash", SessionKind.Personal, now);
			context.Add(account);
			context.Add(PushDevice.Register(account.Id, session.FamilyId, "token", now).Value);
			var window = new ProposalWindow("Europe/Brussels", [new DayPlan { Date = DateOnly.FromDateTime(now.UtcDateTime) }], new ProposalInputs(1, "mark"));
			context.Add(SchedulePlan.From(ScheduleProposal.Create(account.Id, window, now), null, now));
			var saved = await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync().ConfigureAwait(false);
			Assert.True(saved.IsSuccess, saved.IsSuccess ? string.Empty : saved.Error.Code);
		}
	}

	/// <summary>
	/// Creates a context on the database of this test.
	/// </summary>
	/// <returns>The context.</returns>
	private VeyraDbContext CreateContext() =>
		new(new DbContextOptionsBuilder<VeyraDbContext>().UseNpgsql(container.GetConnectionString()).Options);

	/// <summary>
	/// Waits until the drain recorded an attempt and marked every queued message as processed.
	/// </summary>
	/// <returns>The attempts.</returns>
	private async Task<IReadOnlyList<PushAttempt>> WaitForAttemptsAsync()
	{
		for (var round = 0; round < Attempts; round++)
		{
			var context = CreateContext();
			await using (context.ConfigureAwait(false))
			{
				var found = await context.Set<PushAttempt>().AsNoTracking().ToListAsync().ConfigureAwait(false);
				if (found.Count > 0 && await context.Set<OutboxMessage>().AllAsync(message => message.Processed).ConfigureAwait(false))
				{
					return found;
				}
			}

			await Task.Delay(TimeSpan.FromMilliseconds(500)).ConfigureAwait(false);
		}

		return [];
	}

	/// <summary>
	/// Builds the worker host on the database of this test.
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
		return builder.Build();
	}
	#endregion
}
