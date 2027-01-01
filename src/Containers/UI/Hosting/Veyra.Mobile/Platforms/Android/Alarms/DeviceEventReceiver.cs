namespace Veyra.Mobile.Alarms;

using Android.App;
using Android.Content;
using Android.OS;
using Veyra.Mobile.Device;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers alarms and reminders again after the events at which Android drops or forbids them: restart,
///               update, a changed clock or zone, and a changed exact alarm permission. Before the first unlock only the
///               alarm book can be used.
/// </summary>
[BroadcastReceiver(Enabled = true, Exported = false, DirectBootAware = true)]
[IntentFilter([Intent.ActionLockedBootCompleted, Intent.ActionBootCompleted, Intent.ActionTimezoneChanged, Intent.ActionTimeChanged, Intent.ActionMyPackageReplaced, "android.app.action.SCHEDULE_EXACT_ALARM_PERMISSION_STATE_CHANGED"])]
public sealed class DeviceEventReceiver : BroadcastReceiver
{
	#region Public Methods
	/// <inheritdoc />
	public override void OnReceive(Context? context, Intent? intent)
	{
		if (context is null || intent?.Action is not { } action)
		{
			return;
		}

		var book = HostServices.Get<AlarmBook>();
		var registrar = HostServices.Get<AlarmRegistrar>();
		if (registrar.HasLostExact(AndroidDevicePermissions.CanScheduleExactAlarms(context)))
		{
			AlarmNotifications.ExactAlarmsOff(context);
		}

		AlarmNotifications.ClearExactAlarmsOff(context);

		registrar.ArmStored(HostServices.Get<AlarmRinger>().Ringing?.RequestCode);
		if (string.Equals(action, Intent.ActionLockedBootCompleted, StringComparison.Ordinal) || !IsUnlocked(context))
		{
			if (book.IsDamaged)
			{
				AlarmNotifications.RestoreNeeded(context);
			}

			return;
		}

		HostServices.Continue(this, cancellationToken => HostServices.Get<DeviceRestore>().RestoreAsync(cancellationToken));
	}

	/// <summary>
	/// Says whether the app's encrypted files can be reached.
	/// </summary>
	/// <param name="context">The context.</param>
	/// <returns>True after the first unlock since the start.</returns>
	public static bool IsUnlocked(Context context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return !OperatingSystem.IsAndroidVersionAtLeast(24)
			|| context.GetSystemService(Context.UserService) is not UserManager users
			|| users.IsUserUnlocked;
	}
	#endregion
}
