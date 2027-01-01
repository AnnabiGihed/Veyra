namespace Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Brings the phone and the server back in line.
/// </summary>
public interface IDeviceSynchronizer
{
	#region Methods
	/// <summary>
	/// Replays waiting actions and reconciles alarms and reminders; does nothing when signed out or in the demo.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the run ends.</returns>
	Task SynchronizeAsync(CancellationToken cancellationToken);
	#endregion
}
