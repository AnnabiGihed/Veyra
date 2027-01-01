namespace Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the phone's reminder notifications in line with the server.
/// </summary>
public interface IReminderCoordinator
{
	#region Methods
	/// <summary>
	/// Fetches the reminders when possible and reconciles the notifications.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the notifications match.</returns>
	Task SynchronizeAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Schedules everything again from the stored reminders, without the network.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when they are scheduled.</returns>
	Task RestoreAsync(CancellationToken cancellationToken);
	#endregion
}
