namespace Veyra.ApiService.Features.Catalog;

using System.Data.Common;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.Application.Features.Catalog.Seed;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills an empty development catalogue at start. It is registered in Development only and never stops the
///               host.
/// </summary>
/// <param name="scopes">Creates the scope of the work.</param>
/// <param name="logger">The log.</param>
public sealed partial class CatalogSeedingService(IServiceScopeFactory scopes, ILogger<CatalogSeedingService> logger) : IHostedService
{
	#region IHostedService Implementation
	/// <inheritdoc />
	public async Task StartAsync(CancellationToken cancellationToken)
	{
		try
		{
			var scope = scopes.CreateAsyncScope();
			await using (scope.ConfigureAwait(false))
			{
				var seeded = await scope.ServiceProvider.GetRequiredService<ISender>()
					.Send(new SeedCatalogCommand(), cancellationToken)
					.ConfigureAwait(false);
				if (seeded.IsFailure)
				{
					LogNotSeeded(logger, seeded.Error.Code, null);
				}
			}
		}
		catch (Exception failure) when (failure is DbException || failure.InnerException is DbException)
		{
			// Without a migrated database there is nothing to fill; the next start tries again.
			LogNotSeeded(logger, failure.GetType().Name, failure);
		}
	}

	/// <inheritdoc />
	public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records that the sample catalogue is missing; the host starts without it.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="reason">The error code, or the type of the database failure.</param>
	/// <param name="failure">The database failure, or <see langword="null"/> when the command was refused.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "The sample catalogue was not added: {Reason}")]
	private static partial void LogNotSeeded(ILogger logger, string reason, Exception? failure);
	#endregion
}
