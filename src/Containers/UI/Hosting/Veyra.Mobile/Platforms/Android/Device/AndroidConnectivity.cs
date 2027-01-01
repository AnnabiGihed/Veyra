namespace Veyra.Mobile.Device;

using Microsoft.Maui.Networking;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Tells from MAUI's network information whether the phone has a network.
/// </summary>
public sealed class AndroidConnectivity : Veyra.ViewModels.Platform.IConnectivity, IDisposable
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AndroidConnectivity"/> class.
	/// </summary>
	public AndroidConnectivity() => Connectivity.Current.ConnectivityChanged += OnChanged;
	#endregion

	#region Events
	/// <inheritdoc />
	public event EventHandler? Changed;
	#endregion

	#region Properties
	/// <inheritdoc />
	public bool IsOnline => Connectivity.Current.NetworkAccess is NetworkAccess.Internet or NetworkAccess.ConstrainedInternet;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public void Dispose() => Connectivity.Current.ConnectivityChanged -= OnChanged;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Passes the change on, on the UI thread as the contract asks.
	/// </summary>
	/// <param name="sender">The source.</param>
	/// <param name="arguments">The new network state.</param>
	private void OnChanged(object? sender, ConnectivityChangedEventArgs arguments) =>
		MainThread.BeginInvokeOnMainThread(() => Changed?.Invoke(this, EventArgs.Empty));
	#endregion
}
