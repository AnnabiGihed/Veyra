namespace Veyra.ApiService.Features.Hosting;

using Microsoft.EntityFrameworkCore;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Applies pending migrations at start, so a local database is ready. It is registered in Development only.
/// </summary>
/// <param name="scopes">Creates the scope of the work.</param>
public sealed class DatabaseMigrationService(IServiceScopeFactory scopes) : IHostedService
{
	#region Constants
	/// <summary>
	/// The setting that switches the migration on.
	/// </summary>
	public const string SettingName = "Database:MigrateOnStart";
	#endregion

	#region IHostedService Implementation
	/// <inheritdoc />
	public async Task StartAsync(CancellationToken cancellationToken)
	{
		var scope = scopes.CreateAsyncScope();
		await using (scope.ConfigureAwait(false))
		{
			await scope.ServiceProvider.GetRequiredService<VeyraDbContext>().Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
		}
	}

	/// <inheritdoc />
	public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
	#endregion
}
