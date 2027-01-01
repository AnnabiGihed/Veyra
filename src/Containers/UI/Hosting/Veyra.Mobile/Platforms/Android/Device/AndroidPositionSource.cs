namespace Veyra.Mobile.Device;

using System.Runtime.Versioning;
using Android.Content;
using Android.Content.PM;
using Android.Locations;
using Android.OS;
using Android.Provider;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads one position from Android with coarse access only. It asks the fused, the network and, from Android 12
///               on, the GPS provider together, because each of them stays silent on some phones and in some places.
/// </summary>
public sealed class AndroidPositionSource : IPositionSource
{
	#region IPositionSource Implementation
	/// <inheritdoc />
	public bool IsSwitchedOn =>
		Android.App.Application.Context.GetSystemService(Context.LocationService) is LocationManager manager && UsableProviders(manager).Count > 0;

	/// <inheritdoc />
	public async Task<bool> RequestPermissionAsync(CancellationToken cancellationToken)
	{
		var context = Android.App.Application.Context;
		if (IsAllowed(context))
		{
			return true;
		}

		await ActivityRequests
			.RequestPermissionsAsync([Android.Manifest.Permission.AccessCoarseLocation], cancellationToken)
			.ConfigureAwait(false);
		return IsAllowed(context);
	}

	/// <inheritdoc />
	public async Task<CoarsePosition?> ReadAsync(CancellationToken cancellationToken)
	{
		var context = Android.App.Application.Context;
		if (context.GetSystemService(Context.LocationService) is not LocationManager manager)
		{
			return null;
		}

		var attempts = UsableProviders(manager)
			.Select(provider => (Func<CancellationToken, Task<CoarsePosition?>>)(token => AskAsync(context, manager, provider, token)));
		return await FirstPosition.FindAsync(attempts, cancellationToken).ConfigureAwait(false);
	}

	/// <inheritdoc />
	public CoarsePosition? FindRecent(TimeSpan maximumAge)
	{
		if (Android.App.Application.Context.GetSystemService(Context.LocationService) is not LocationManager manager)
		{
			return null;
		}

		try
		{
			var newest = UsableProviders(manager)
				.Select(manager.GetLastKnownLocation)
				.OfType<Location>()
				.Where(location => AgeOf(location) <= maximumAge)
				.MinBy(AgeOf);
			return newest is null ? null : new CoarsePosition(newest.Latitude, newest.Longitude);
		}
		catch (Java.Lang.SecurityException exception)
		{
			throw new InvalidOperationException("Android refused to read the last position.", exception);
		}
	}

	/// <inheritdoc />
	public Task OpenSettingsAsync(LocationProblem problem, CancellationToken cancellationToken) =>
		SettingsPage.OpenAsync(problem == LocationProblem.NotAllowed ? SettingsPage.OfApp() : new Intent(Settings.ActionLocationSourceSettings));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Says whether coarse location access is allowed.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <returns>Whether it is.</returns>
	private static bool IsAllowed(Context context) =>
		context.CheckSelfPermission(Android.Manifest.Permission.AccessCoarseLocation) == Permission.Granted;

	/// <summary>
	/// Measures the age of a position with the clock that runs since the phone started, which nobody can set.
	/// </summary>
	/// <param name="location">The position.</param>
	/// <returns>Its age.</returns>
	private static TimeSpan AgeOf(Location location) =>
		TimeSpan.FromMilliseconds(SystemClock.ElapsedRealtime()) - TimeSpan.FromMicroseconds(location.ElapsedRealtimeNanos / 1000);

	/// <summary>
	/// Lists the enabled providers that work with coarse access.
	/// </summary>
	/// <param name="manager">The location manager.</param>
	/// <returns>Their names; none when location is off or the phone has none.</returns>
	private static List<string> UsableProviders(LocationManager manager)
	{
		string[] allowed = OperatingSystem.IsAndroidVersionAtLeast(31)
			? [LocationManager.FusedProvider, LocationManager.NetworkProvider, LocationManager.GpsProvider]
			: [LocationManager.NetworkProvider];
		return allowed.Where(manager.IsProviderEnabled).ToList();
	}

	/// <summary>
	/// Asks one provider for a position.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="manager">The location manager.</param>
	/// <param name="provider">The provider.</param>
	/// <param name="cancellationToken">A token to stop waiting.</param>
	/// <returns>The position, or null when the provider has none.</returns>
	/// <exception cref="InvalidOperationException">Android refused, or the provider is gone.</exception>
	private static async Task<CoarsePosition?> AskAsync(Context context, LocationManager manager, string provider, CancellationToken cancellationToken)
	{
		try
		{
			var fix = OperatingSystem.IsAndroidVersionAtLeast(30)
				? await CurrentFixAsync(context, manager, provider, cancellationToken).ConfigureAwait(false)
				: await SingleUpdateAsync(manager, provider, cancellationToken).ConfigureAwait(false);
			return fix is null ? null : new CoarsePosition(fix.Latitude, fix.Longitude);
		}
		catch (Java.Lang.SecurityException exception)
		{
			throw new InvalidOperationException("Android refused to read the position.", exception);
		}
		catch (Java.Lang.IllegalArgumentException exception)
		{
			throw new InvalidOperationException("Android has no such position provider.", exception);
		}
	}

	/// <summary>
	/// Asks for the current position, from Android 11 on.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <param name="manager">The location manager.</param>
	/// <param name="provider">The provider.</param>
	/// <param name="cancellationToken">A token to stop waiting.</param>
	/// <returns>The fix, or null when there is none.</returns>
	[SupportedOSPlatform("android30.0")]
	private static async Task<Location?> CurrentFixAsync(
		Context context,
		LocationManager manager,
		string provider,
		CancellationToken cancellationToken)
	{
		if (context.MainExecutor is not { } executor)
		{
			return null;
		}

		// The receiver is never disposed: Android may still answer after the wait has ended, and an answer to a disposed
		// object ends the app.
		using var signal = new CancellationSignal();
		var receiver = new Receiver();
		try
		{
			manager.GetCurrentLocation(provider, signal, executor, receiver);
			return await receiver.Fix.WaitAsync(cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			// Here and not from the token, whose registration would be gone before it ran; after an answer it does nothing.
			signal.Cancel();
		}
	}

	/// <summary>
	/// Asks for one update and stops listening, before Android 11.
	/// </summary>
	/// <param name="manager">The location manager.</param>
	/// <param name="provider">The provider.</param>
	/// <param name="cancellationToken">A token to stop waiting.</param>
	/// <returns>The fix, or null when the provider is switched off meanwhile.</returns>
	[UnsupportedOSPlatform("android30.0")]
	private static async Task<Location?> SingleUpdateAsync(
		LocationManager manager,
		string provider,
		CancellationToken cancellationToken)
	{
		// Not disposed, as above: an update may already be on its way when listening stops.
		var receiver = new Receiver();
		try
		{
			manager.RequestSingleUpdate(provider, receiver, Looper.MainLooper);
			return await receiver.Fix.WaitAsync(cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			manager.RemoveUpdates(receiver);
		}
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Receives the one fix, from either of Android's two ways of asking.
	/// </summary>
	private sealed class Receiver : Java.Lang.Object, Java.Util.Functions.IConsumer, ILocationListener
	{
		#region Fields
		/// <summary>
		/// Completed by the first answer.
		/// </summary>
		private readonly TaskCompletionSource<Location?> fix = new(TaskCreationOptions.RunContinuationsAsynchronously);
		#endregion

		#region Properties
		/// <summary>
		/// Gets the answer.
		/// </summary>
		public Task<Location?> Fix => fix.Task;
		#endregion

		#region IConsumer Implementation
		/// <inheritdoc />
		public void Accept(Java.Lang.Object? t) => fix.TrySetResult(t as Location);
		#endregion

		#region ILocationListener Implementation
		/// <inheritdoc />
		public void OnLocationChanged(Location location) => fix.TrySetResult(location);

		/// <inheritdoc />
		public void OnProviderDisabled(string provider) => fix.TrySetResult(null);

		/// <inheritdoc />
		public void OnProviderEnabled(string provider)
		{
			// Only the answer to the one request counts.
		}

		/// <inheritdoc />
		public void OnStatusChanged(string? provider, Availability status, Bundle? extras)
		{
			// Only the answer to the one request counts.
		}
		#endregion
	}
	#endregion
}
