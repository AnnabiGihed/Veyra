namespace Veyra.Mobile.Device;

using System.Collections.Concurrent;
using Android.App;
using Android.Content;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns Android's request and callback pairs of the current activity into tasks; MainActivity reports the
///               callbacks.
/// </summary>
public static class ActivityRequests
{
	#region Constants
	/// <summary>
	/// The request codes start above this, away from the small numbers other components of the activity tend to use, so
	/// that none of their callbacks is taken for one of these.
	/// </summary>
	private const int FirstCodeBase = 7000;
	#endregion

	#region Static Instances
	/// <summary>
	/// The permission requests waiting for an answer.
	/// </summary>
	private static readonly ConcurrentDictionary<int, TaskCompletionSource> Permissions = new();

	/// <summary>
	/// The started activities waiting for a result.
	/// </summary>
	private static readonly ConcurrentDictionary<int, TaskCompletionSource<Intent?>> Results = new();

	#endregion

	#region Fields
	/// <summary>
	/// The last request code handed out.
	/// </summary>
	private static int lastCode = FirstCodeBase;
	#endregion

	#region Public Methods
	/// <summary>
	/// Asks for permissions and waits until the person answered; the caller then reads what was granted.
	/// </summary>
	/// <param name="permissions">The permission names.</param>
	/// <param name="cancellationToken">A token to stop waiting.</param>
	/// <returns>False when no activity is in front to ask with.</returns>
	public static async Task<bool> RequestPermissionsAsync(string[] permissions, CancellationToken cancellationToken)
	{
		var code = Interlocked.Increment(ref lastCode);
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		Permissions[code] = completion;
		if (!await TryStartAsync(activity => activity.RequestPermissions(permissions, code)).ConfigureAwait(false))
		{
			Permissions.TryRemove(code, out _);
			return false;
		}

		await completion.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
		return true;
	}

	/// <summary>
	/// Starts a system page that returns something and waits for it.
	/// </summary>
	/// <param name="intent">The page to open.</param>
	/// <param name="cancellationToken">A token to stop waiting.</param>
	/// <returns>The returned intent, or null when the person cancelled or the page could not be opened.</returns>
	public static async Task<Intent?> StartForResultAsync(Intent intent, CancellationToken cancellationToken)
	{
		var code = Interlocked.Increment(ref lastCode);
		var completion = new TaskCompletionSource<Intent?>(TaskCreationOptions.RunContinuationsAsynchronously);
		Results[code] = completion;
		if (!await TryStartAsync(activity => activity.StartActivityForResult(intent, code)).ConfigureAwait(false))
		{
			Results.TryRemove(code, out _);
			return null;
		}

		return await completion.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Records the answer to a permission request.
	/// </summary>
	/// <param name="requestCode">The request.</param>
	public static void CompletePermissions(int requestCode)
	{
		if (Permissions.TryRemove(requestCode, out var completion))
		{
			completion.TrySetResult();
		}
	}

	/// <summary>
	/// Records the result of a started page.
	/// </summary>
	/// <param name="requestCode">The request.</param>
	/// <param name="resultCode">Whether it was confirmed.</param>
	/// <param name="data">What it returned.</param>
	public static void CompleteResult(int requestCode, Result resultCode, Intent? data)
	{
		if (Results.TryRemove(requestCode, out var completion))
		{
			completion.TrySetResult(resultCode == Result.Ok ? data : null);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Runs a start on the UI thread with the activity in front.
	/// </summary>
	/// <param name="start">What to start.</param>
	/// <returns>False when there is no activity or Android has no page for it.</returns>
	private static Task<bool> TryStartAsync(Action<Activity> start) => MainThread.InvokeOnMainThreadAsync(() =>
	{
		var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
		if (activity is null)
		{
			return false;
		}

		try
		{
			start(activity);
			return true;
		}
		catch (ActivityNotFoundException)
		{
			return false;
		}
	});
	#endregion
}
