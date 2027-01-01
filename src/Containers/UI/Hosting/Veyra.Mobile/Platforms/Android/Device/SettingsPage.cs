namespace Veyra.Mobile.Device;

using Android.Content;
using Android.Provider;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Opens pages of the phone's settings, where a person changes what the app itself may not change.
/// </summary>
internal static class SettingsPage
{
	#region Public Methods
	/// <summary>
	/// Names this app for a settings page.
	/// </summary>
	/// <returns>The package address.</returns>
	public static Android.Net.Uri? AddressOfApp() =>
		Android.Net.Uri.FromParts("package", Android.App.Application.Context.PackageName, null);

	/// <summary>
	/// Describes the general settings page of the app, which also lists its permissions.
	/// </summary>
	/// <returns>The intent.</returns>
	public static Intent OfApp() => new(Settings.ActionApplicationDetailsSettings, AddressOfApp());

	/// <summary>
	/// Opens a settings page, or the page of the app on a phone that lacks it.
	/// </summary>
	/// <param name="intent">The page.</param>
	/// <returns>A task that completes when the page was asked to open.</returns>
	public static Task OpenAsync(Intent intent) => MainThread.InvokeOnMainThreadAsync(() =>
	{
		intent.AddFlags(ActivityFlags.NewTask);
		try
		{
			Android.App.Application.Context.StartActivity(intent);
		}
		catch (ActivityNotFoundException)
		{
			Android.App.Application.Context.StartActivity(OfApp().AddFlags(ActivityFlags.NewTask));
		}
	});
	#endregion
}
