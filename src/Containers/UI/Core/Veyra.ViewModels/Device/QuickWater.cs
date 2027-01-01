namespace Veyra.ViewModels.Device;

using Microsoft.Extensions.Logging;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records a drink from a notification or the widget, without the app being open, through the same waiting
///               actions as the screen.
/// </summary>
/// <param name="sessions">Says whose drink it is.</param>
/// <param name="outbox">Keeps and sends the action.</param>
/// <param name="cache">Holds the person's quick amounts.</param>
/// <param name="localizer">Words the waiting action.</param>
/// <param name="logger">Records the type of a failed send.</param>
public sealed partial class QuickWater(ISessionManager sessions, IOfflineOutbox outbox, IReadCache cache, ILocalizer localizer, ILogger<QuickWater> logger)
{
	#region Constants
	/// <summary>
	/// The amount when the person chose none.
	/// </summary>
	public const int DefaultAmountMl = 250;
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads the first quick amount of the person, without the network.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The amount in millilitres.</returns>
	public async Task<int> AmountAsync(CancellationToken cancellationToken)
	{
		var settings = await cache
			.ReadAsync<HydrationSettingsView>(Endpoints.HydrationSettings().Path, cancellationToken)
			.ConfigureAwait(false);
		return settings?.Settings.QuickAmountsMl is { Count: > 0 } amounts ? amounts[0] : DefaultAmountMl;
	}

	/// <summary>
	/// Stores the drink, so that the tap can be confirmed at once; <see cref="SendAsync"/> sends it afterwards.
	/// </summary>
	/// <param name="source">Where the person tapped.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stored amount, or null when nothing was stored (signed out, demo, or the store is full).</returns>
	public async Task<int?> AddAsync(WaterSource source, CancellationToken cancellationToken)
	{
		// A process started by the tap has not read the stored session yet.
		if (sessions.State != SessionState.Demo)
		{
			await sessions.RestoreAsync(cancellationToken).ConfigureAwait(false);
		}

		var amount = await AmountAsync(cancellationToken).ConfigureAwait(false);
		var outcome = await outbox
			.EnqueueAsync(
				OfflineActionKind.AddWater,
				localizer.Format("Water.Amount", amount),
				(id, at) => Endpoints.AddWater(new AddWaterRequest(id, at, at, amount, source)),
				cancellationToken)
			.ConfigureAwait(false);
		if (outcome is not (EnqueueOutcome.Accepted or EnqueueOutcome.AcceptedNearCapacity))
		{
			return null;
		}

		return amount;
	}

	/// <summary>
	/// Tries to send what is waiting. A failure is only logged, by its type: the drink stays queued and the next
	/// synchronization sends it.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the attempt ended.</returns>
	/// <exception cref="OperationCanceledException">The token was cancelled.</exception>
	public async Task SendAsync(CancellationToken cancellationToken)
	{
		try
		{
			await outbox.ReplayAsync(cancellationToken).ConfigureAwait(false);
		}

		// The boundary of a best-effort step after the person was already answered.
		catch (Exception exception) when (exception is not OutOfMemoryException
			&& !(exception is OperationCanceledException && cancellationToken.IsCancellationRequested))
		{
			LogNotSent(logger, exception.GetType().Name);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Logs a send that failed. The message of the failure is left out, as it may hold personal data.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="kind">The exception type.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "Sending a drink from a tap failed with {Kind}")]
	private static partial void LogNotSent(ILogger logger, string kind);
	#endregion
}
