namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the way out when the stored data stays unreadable: "Reset Veyra on this phone". Only a phone host
///               registers it.
/// </summary>
public interface IDeviceReset
{
	#region Methods
	/// <summary>
	/// Cancels every alarm and reminder, deletes every stored file and drops the key. Actions that were never sent are
	/// lost; the data on the server stays. Ask the person to confirm before calling.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the phone is reset.</returns>
	/// <exception cref="IOException">Something could not be removed; calling again continues.</exception>
	/// <exception cref="UnauthorizedAccessException">A file is not accessible.</exception>
	Task ResetAsync(CancellationToken cancellationToken);
	#endregion
}
