namespace Veyra.ViewModels.Device;

using Microsoft.Extensions.Logging;
using Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Has what happened to an alarm recorded as soon as the encrypted files can be written. The event itself is
///               already durable in the <see cref="AlarmBook"/>, so a failure or a stopped process loses nothing.
/// </summary>
/// <param name="log">Records the waiting events.</param>
/// <param name="isUnlocked">Whether the app's encrypted files can be opened.</param>
/// <param name="logger">Records the type of a failed recording; nothing is logged without it.</param>
public sealed partial class AlarmJournal(IAlarmDeliveryLog log, Func<bool> isUnlocked, ILogger<AlarmJournal>? logger = null)
{
	#region Public Methods
	/// <summary>
	/// Records the waiting events when the phone is unlocked.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the attempt ended. A failed recording does not fail it.</returns>
	/// <exception cref="OperationCanceledException">The token was cancelled.</exception>
	public async Task FlushAsync(CancellationToken cancellationToken)
	{
		if (!isUnlocked())
		{
			return;
		}

		try
		{
			await log.ApplyWaitingAsync(cancellationToken).ConfigureAwait(false);
		}

		// Whatever fails here, the alarm itself must still ring, snooze or stop; the events wait for the next attempt.
		catch (Exception exception) when (exception is not OutOfMemoryException
			&& !(exception is OperationCanceledException && cancellationToken.IsCancellationRequested))
		{
			// Every reconciliation records the backlog first, so nothing has to be kept here.
			if (logger is not null)
			{
				LogNotRecorded(logger, exception.GetType().Name);
			}
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Logs a recording that failed. The message of the failure is left out, as it may hold personal data.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="kind">The exception type.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "Recording alarm events failed with {Kind}")]
	private static partial void LogNotRecorded(ILogger logger, string kind);
	#endregion
}
