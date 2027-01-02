namespace Veyra.Mobile;

using Android.App;
using Android.Runtime;
using Veyra.Mobile.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Connects the Android application lifecycle to the MAUI host.
/// </summary>
[Application]
public sealed class MainApplication : MauiApplication
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="MainApplication" /> class for an application instance created by Android.
	/// </summary>
	/// <param name="handle">The native application instance.</param>
	/// <param name="ownership">The JNI reference ownership for the native handle.</param>
	public MainApplication(nint handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
		// Android owns application startup and instantiates this managed wrapper through JNI.
	}
	#endregion

	#region Overrides
	/// <inheritdoc />
	public override void OnCreate()
	{
		// Nothing rings yet, so a raised volume is left over from an alarm that Android ended together with the app.
		new AlarmStreamVolume(this).Restore();
		base.OnCreate();
	}

	/// <inheritdoc />
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
	#endregion
}
