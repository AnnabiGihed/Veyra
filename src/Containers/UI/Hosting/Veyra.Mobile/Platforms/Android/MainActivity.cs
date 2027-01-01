namespace Veyra.Mobile;

using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Runtime;
using Veyra.Mobile.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the launcher activity; it keeps the MAUI window across configuration changes and reports Android's
///               callbacks.
/// </summary>
[Activity(Name = "com.annabigihed.veyra.MainActivity", Theme = "@style/Maui.MainTheme.NoActionBar", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = MainActivity.HandledChanges)]
public sealed class MainActivity : MauiAppCompatActivity
{
	#region Constants
	/// <summary>
	/// The configuration changes the activity handles itself, so that Android keeps the window instead of recreating it.
	/// </summary>
	private const ConfigChanges HandledChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode
		| ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density;
	#endregion

	#region Overrides
	/// <inheritdoc />
	public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Permission[] grantResults)
	{
		base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
		ActivityRequests.CompletePermissions(requestCode);
	}

	/// <inheritdoc />
	protected override void OnActivityResult(int requestCode, [GeneratedEnum] Result resultCode, Intent? data)
	{
		base.OnActivityResult(requestCode, resultCode, data);
		ActivityRequests.CompleteResult(requestCode, resultCode, data);
	}
	#endregion
}
