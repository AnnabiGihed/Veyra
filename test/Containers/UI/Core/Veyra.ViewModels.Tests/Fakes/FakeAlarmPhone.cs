namespace Veyra.ViewModels.Tests.Fakes;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands for Android: it remembers what is armed and can refuse, stop or drop registrations.
/// </summary>
public sealed class FakeAlarmPhone : IAlarmScheduler, IDevicePermissions
{
	#region Properties
	/// <summary>
	/// Gets every accepted registration in order.
	/// </summary>
	public IList<AlarmRegistration> Registered { get; } = [];

	/// <summary>
	/// Gets what is armed now, by request code.
	/// </summary>
	public IDictionary<int, AlarmRegistration> Armed { get; } = new Dictionary<int, AlarmRegistration>();

	/// <summary>
	/// Gets the cancelled request codes.
	/// </summary>
	public IList<int> Cancelled { get; } = [];

	/// <summary>
	/// Gets the cancelled ranges.
	/// </summary>
	public IList<(int First, int Last)> Ranges { get; } = [];

	/// <summary>
	/// Gets the shown missed-alarm notices.
	/// </summary>
	public IList<MissedAlarmNotice> Notices { get; } = [];

	/// <summary>
	/// Gets or sets a value indicating whether registrations are refused.
	/// </summary>
	public bool IsRefusing { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the process stops at the next call.
	/// </summary>
	public bool IsStopping { get; set; }
	#endregion

	#region IAlarmScheduler Implementation
	/// <inheritdoc />
	public Task<bool> RegisterAsync(AlarmRegistration registration, CancellationToken cancellationToken)
	{
		Stop();
		if (!IsRefusing)
		{
			Registered.Add(registration);
			Armed[registration.RequestCode] = registration;
		}

		return Task.FromResult(!IsRefusing);
	}

	/// <inheritdoc />
	public Task CancelAsync(int requestCode, Guid stableId, CancellationToken cancellationToken)
	{
		Stop();
		Cancelled.Add(requestCode);
		Armed.Remove(requestCode);
		return Task.CompletedTask;
	}

	/// <inheritdoc />
	public Task CancelRangeAsync(int firstRequestCode, int lastRequestCode, CancellationToken cancellationToken)
	{
		Stop();
		Ranges.Add((firstRequestCode, lastRequestCode));
		foreach (var code in Armed.Keys.Where(code => code >= firstRequestCode && code <= lastRequestCode).ToList())
		{
			Armed.Remove(code);
		}

		return Task.CompletedTask;
	}

	/// <inheritdoc />
	public Task<bool> NotifyMissedAsync(MissedAlarmNotice notice, CancellationToken cancellationToken)
	{
		Notices.Add(notice);
		return Task.FromResult(true);
	}

	/// <inheritdoc />
	public Task<bool> ScheduleTestAsync(TimeSpan delay, string title, CancellationToken cancellationToken) => Task.FromResult(true);
	#endregion

	#region IDevicePermissions Implementation
	/// <inheritdoc />
	public Task<AlarmPermissions> ReadAsync(CancellationToken cancellationToken) => Task.FromResult(new AlarmPermissions(true, true, true));

	/// <inheritdoc />
	public Task<bool> RequestNotificationsAsync(CancellationToken cancellationToken) => Task.FromResult(true);

	/// <inheritdoc />
	public Task OpenExactAlarmSettingsAsync(CancellationToken cancellationToken) => Task.CompletedTask;

	/// <inheritdoc />
	public Task OpenFullScreenSettingsAsync(CancellationToken cancellationToken) => Task.CompletedTask;

	/// <inheritdoc />
	public Task OpenNotificationSettingsAsync(CancellationToken cancellationToken) => Task.CompletedTask;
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
