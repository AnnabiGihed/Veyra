namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the alarm screen: registration status, permissions and the test alarm.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="alarms">Synchronizes the alarms.</param>
/// <param name="scheduler">Rings the test alarm.</param>
/// <param name="permissions">Requests permissions.</param>
public sealed class AlarmsViewModel(
	ScreenServices services,
	IAlarmCoordinator alarms,
	IAlarmScheduler scheduler,
	IDevicePermissions permissions) : ScreenViewModel(services)
{
	#region Static Instances
	/// <summary>
	/// The wait before the test alarm rings.
	/// </summary>
	private static readonly TimeSpan TestDelay = TimeSpan.FromSeconds(10);
	#endregion

	#region Properties
	/// <summary>
	/// Gets what is registered, or null in the demo.
	/// </summary>
	public AlarmReport? Report => alarms.Latest;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public override void Follow() => alarms.LatestChanged += OnLatestChanged;

	/// <inheritdoc />
	public override void Unfollow() => alarms.LatestChanged -= OnLatestChanged;

	/// <summary>
	/// Asks for the notification permission.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the status is read again.</returns>
	public async Task AllowNotificationsAsync(CancellationToken cancellationToken)
	{
		if (!await permissions.RequestNotificationsAsync(cancellationToken).ConfigureAwait(false))
		{
			await permissions.OpenNotificationSettingsAsync(cancellationToken).ConfigureAwait(false);
		}

		await LoadAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Opens the system page for exact alarms.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the page opened.</returns>
	public Task AllowExactAlarmsAsync(CancellationToken cancellationToken) => permissions.OpenExactAlarmSettingsAsync(cancellationToken);

	/// <summary>
	/// Opens the system page for full-screen alarms.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the page opened.</returns>
	public Task AllowFullScreenAsync(CancellationToken cancellationToken) => permissions.OpenFullScreenSettingsAsync(cancellationToken);

	/// <summary>
	/// Rings an alarm in ten seconds.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task TestAsync(CancellationToken cancellationToken)
	{
		var isScheduled = await scheduler.ScheduleTestAsync(TestDelay, Localizer["Notification.Test.Title"], cancellationToken).ConfigureAwait(false);
		Say(isScheduled ? "Alarms.TestScheduled" : "Alarms.TestRefused", !isScheduled);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Report is { Statuses.Count: > 0 };

	/// <inheritdoc />
	protected override Task LoadCoreAsync(CancellationToken cancellationToken) => alarms.SynchronizeAsync(cancellationToken);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Redraws the warnings after a permission or the schedule changed.
	/// </summary>
	/// <param name="sender">The coordinator.</param>
	/// <param name="arguments">Nothing.</param>
	private void OnLatestChanged(object? sender, EventArgs arguments) => Notify();
	#endregion
}
