namespace Veyra.ViewModels.Tests.Fakes;

using Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands for the Android reminder scheduler.
/// </summary>
public sealed class FakeReminderPhone : IReminderScheduler, IReminderReset
{
	#region Properties
	/// <summary>
	/// Gets what is scheduled now, by request code.
	/// </summary>
	public IDictionary<int, ReminderRegistration> Armed { get; } = new Dictionary<int, ReminderRegistration>();

	/// <summary>
	/// Gets the number of scheduling attempts.
	/// </summary>
	public int Attempts { get; private set; }

	/// <summary>
	/// Gets or sets a value indicating whether reminders are refused.
	/// </summary>
	public bool IsRefusing { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the process stops at the next call.
	/// </summary>
	public bool IsStopping { get; set; }
	#endregion

	#region IReminderScheduler Implementation
	/// <inheritdoc />
	public Task<bool> ScheduleAsync(ReminderRegistration registration, CancellationToken cancellationToken)
	{
		Stop();
		Attempts++;
		if (!IsRefusing)
		{
			Armed[registration.RequestCode] = registration;
		}

		return Task.FromResult(!IsRefusing);
	}

	/// <inheritdoc />
	public Task CancelAsync(int requestCode, Guid id, CancellationToken cancellationToken)
	{
		Stop();
		Armed.Remove(requestCode);
		return Task.CompletedTask;
	}
	#endregion

	#region IReminderReset Implementation
	/// <inheritdoc />
	public Task CancelAllAsync(CancellationToken cancellationToken)
	{
		Stop();
		Armed.Clear();
		return Task.CompletedTask;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Simulates a process that dies during a platform call.
	/// </summary>
	private void Stop()
	{
		if (IsStopping)
		{
			throw new InvalidOperationException("Stopped.");
		}
	}
	#endregion
}
