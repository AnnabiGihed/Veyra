namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads and requests the Android permissions the app uses; nothing is asked before the person acts.
/// </summary>
public interface IDevicePermissions
{
	#region Methods
	/// <summary>
	/// Reads the current permissions without prompting.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Which alarm and notification permissions the app holds now.</returns>
	Task<AlarmPermissions> ReadAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Asks for the notification permission where Android has one.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether notifications are allowed afterwards.</returns>
	Task<bool> RequestNotificationsAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Opens the system page that allows exact alarms.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the page opened.</returns>
	Task OpenExactAlarmSettingsAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Opens the system page that allows full-screen alarms.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the page opened.</returns>
	Task OpenFullScreenSettingsAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Opens the notification settings of the app.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the page opened.</returns>
	Task OpenNotificationSettingsAsync(CancellationToken cancellationToken);
	#endregion
}
