namespace Veyra.ViewModels.Tests.Device;

using Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Counts the requests to record what waits.
/// </summary>
public sealed class FakeDeliveryLog : IAlarmDeliveryLog
{
	#region Properties
	/// <summary>
	/// Gets how often the backlog was recorded.
	/// </summary>
	public int Applied { get; private set; }

	/// <summary>
	/// Gets or sets a value indicating whether recording fails.
	/// </summary>
	public bool IsFailing { get; set; }
	#endregion

	#region IAlarmDeliveryLog Implementation
	/// <inheritdoc />
	public Task ApplyWaitingAsync(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (IsFailing)
		{
			return Task.FromException(new IOException("No space."));
		}

		Applied++;
		return Task.CompletedTask;
	}
	#endregion
}
