namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Tells whether the phone has a network; a true answer does not promise that the API is reachable.
/// </summary>
public interface IConnectivity
{
	#region Events
	/// <summary>
	/// Raised on the UI thread when <see cref="IsOnline"/> changes.
	/// </summary>
	event EventHandler? Changed;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether a network is available.
	/// </summary>
	bool IsOnline { get; }
	#endregion
}
