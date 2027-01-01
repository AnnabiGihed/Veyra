namespace Veyra.ApiService.Features.Catalog;

using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Application.Features.Catalog.Seed;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds the missing starter content after the start, where <see cref="SettingName"/> asks for it. It never
///               delays or stops the host; what could not be added is tried again at the next start.
/// </summary>
/// <param name="scopes">Creates the scope of each part.</param>
/// <param name="logger">The log.</param>
public sealed partial class CatalogSeedingService(IServiceScopeFactory scopes, ILogger<CatalogSeedingService> logger) : BackgroundService
{
	#region Constants
	/// <summary>
	/// The setting that turns the service on.
	/// </summary>
	public const string SettingName = "Catalog:SeedsStarterContent";
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		// The packs refer to the ingredients, so they come after them.
		await AddAsync(new SeedCatalogCommand(), stoppingToken).ConfigureAwait(false);
		await AddAsync(new SeedProductsCommand(), stoppingToken).ConfigureAwait(false);
		await AddAsync(new SeedSourceGrantsCommand(), stoppingToken).ConfigureAwait(false);
		await AddAsync(new SeedStoresCommand(), stoppingToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Adds one part in a scope of its own, so that a refusal does not take the other parts with it.
	/// </summary>
	/// <param name="command">The part.</param>
	/// <param name="stoppingToken">A token that reports the stop of the host.</param>
	/// <returns>A task that completes when the part was added or its failure was logged.</returns>
	private async Task AddAsync(ICommand command, CancellationToken stoppingToken)
	{
		var part = command.GetType().Name;
		try
		{
			var scope = scopes.CreateAsyncScope();
			await using (scope.ConfigureAwait(false))
			{
				var added = await scope.ServiceProvider.GetRequiredService<ISender>().Send(command, stoppingToken).ConfigureAwait(false);
				if (added.IsFailure)
				{
					LogNotAdded(logger, part, added.Error.Code, null);
				}
				else
				{
					LogChecked(logger, part);
				}
			}
		}

		// The boundary of background work: an exception left here would stop the host.
		catch (Exception failure) when (failure is not OperationCanceledException)
		{
			LogNotAdded(logger, part, failure.GetType().Name, failure);
		}
	}

	/// <summary>
	/// Logs that a part is complete.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="part">The part.</param>
	[LoggerMessage(Level = LogLevel.Information, Message = "The starter content of {Part} is present")]
	private static partial void LogChecked(ILogger logger, string part);

	/// <summary>
	/// Logs that a part was not added.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="part">The part.</param>
	/// <param name="reason">The error code or the type of the failure.</param>
	/// <param name="failure">The failure, if an exception caused it.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "The starter content of {Part} was not added: {Reason}")]
	private static partial void LogNotAdded(ILogger logger, string part, string reason, Exception? failure);
	#endregion
}
