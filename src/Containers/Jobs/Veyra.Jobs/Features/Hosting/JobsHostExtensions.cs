namespace Veyra.Jobs.Features.Hosting;

using Hangfire;
using Hangfire.PostgreSql;
using Pivot.Framework.Application.Abstractions;
using Pivot.Framework.Infrastructure.Abstraction.Outbox.DrainMode;
using Pivot.Framework.Infrastructure.Messaging.EntityFrameworkCore.Extensions;
using Pivot.Framework.Infrastructure.Messaging.EntityFrameworkCore.Outbox.Extensions;
using Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.DomainEvents;
using Pivot.Framework.Infrastructure.Scheduling.Extensions;
using Pivot.Framework.Infrastructure.Scheduling.Options;
using Veyra.Application;
using Veyra.Infrastructure;
using Veyra.Jobs.Features.Operations;
using Veyra.Jobs.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;
using Veyra.ServiceDefaults;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Composes the worker host: scheduled jobs on PostgreSQL and the only draining of the outbox.
/// </summary>
public static class JobsHostExtensions
{
	#region Constants
	/// <summary>
	/// The connection string of the Veyra database.
	/// </summary>
	public const string ConnectionStringName = "Veyra";

	/// <summary>
	/// The setting that names the Hangfire server; a deployment waits for a heartbeat of this name. Without it Hangfire uses
	/// the machine name.
	/// </summary>
	public const string ServerNameSetting = "Jobs:ServerName";

	/// <summary>
	/// The jobs that run at once; few, because the server is shared and small.
	/// </summary>
	private const int WorkerCount = 2;

	/// <summary>
	/// The PostgreSQL schema that holds the Hangfire tables.
	/// </summary>
	private const string SchemaName = "hangfire";
	#endregion

	#region Public Methods
	/// <summary>
	/// Registers the services of the worker.
	/// </summary>
	/// <param name="builder">The host builder.</param>
	/// <returns>The same builder.</returns>
	/// <exception cref="InvalidOperationException">The database connection string is missing.</exception>
	public static HostApplicationBuilder AddVeyraJobs(this HostApplicationBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName)
			?? throw new InvalidOperationException($"ConnectionStrings:{ConnectionStringName} is required.");
		builder.AddServiceDefaults();

		// Some use cases of the application need a signed-in request and cannot be built here; the jobs never ask for them.
		builder.ConfigureContainer(new DefaultServiceProviderFactory(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = false }));
		builder.Services.AddSingleton<ICurrentUserProvider, SystemActor>();
		builder.Services.AddVeyraApplication();
		builder.Services.AddVeyraPersistence(connectionString);
		builder.Services.AddVeyraInfrastructure();
		builder.Services.AddScoped<PriceImportJob>();
		builder.Services.AddScoped<PendingImportJob>();
		builder.Services.AddScoped<RetentionCleanupJob>();
		builder.Services.AddInProcessMessagePublisher();

		// The in-process publisher hands each queued event to the handlers of the application through this dispatcher.
		builder.Services.AddDomainEventDispatcher();
		builder.Services.AddOutboxDraining<VeyraDbContext>(options => options.Mode = OutboxDrainMode.BackgroundPolling);
		builder.Services.AddPivotHangfire(builder.Configuration, options =>
		{
			options.StorageProvider = HangfireStorageProvider.PostgreSql;
			options.ConnectionStringName = ConnectionStringName;
			options.ConfigurePostgreSql = storage => storage.SchemaName = SchemaName;
		});
		var serverName = builder.Configuration[ServerNameSetting];
		builder.Services.AddHangfireServer(options =>
		{
			options.WorkerCount = WorkerCount;
			if (!string.IsNullOrWhiteSpace(serverName))
			{
				options.ServerName = serverName;
			}
		});
		builder.Services.AddPivotRecurringJobs((_, manager, _) =>
		{
			RecurringJobs.Register(manager);
			return Task.CompletedTask;
		});
		return builder;
	}
	#endregion
}
