namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the phone's alarms in line with the approved schedule.
/// </summary>
public interface IAlarmCoordinator
{
	#region Properties
	/// <summary>
	/// Gets what the last reconciliation of the signed-in account found, or null before the first one and without a session.
	/// </summary>
	AlarmReport? Latest { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Fetches the schedule when possible and reconciles the registrations.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>What is registered; null when nobody is signed in.</returns>
	Task<AlarmReport?> SynchronizeAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Registers everything again from the stored schedule, without the network; for boot, update, time and permission events.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>What is registered.</returns>
	Task<AlarmReport> RestoreAsync(CancellationToken cancellationToken);
	#endregion

	#region Events
	/// <summary>
	/// Raised when <see cref="Latest"/> changed, possibly on a background thread: a permission given in the system settings
	/// changes it while a screen is open.
	/// </summary>
	event EventHandler? LatestChanged;
	#endregion
}
