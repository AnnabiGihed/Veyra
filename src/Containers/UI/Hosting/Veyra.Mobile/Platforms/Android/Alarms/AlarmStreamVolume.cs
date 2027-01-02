namespace Veyra.Mobile.Alarms;

using Android.Content;
using Android.Media;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Raises the alarm volume of the phone while an alarm rings when it is too low, and puts it back afterwards.
///               What to put back is stored, so that it is not forgotten when Android ends the app while ringing.
/// </summary>
/// <param name="context">The context.</param>
public sealed class AlarmStreamVolume(Context context)
{
	#region Constants
	/// <summary>
	/// The name of the file with what has to be put back.
	/// </summary>
	private const string FileName = "alarm-volume";

	/// <summary>
	/// The key of the volume the person chose.
	/// </summary>
	private const string ChosenKey = "chosen";

	/// <summary>
	/// The key of the volume it was raised to.
	/// </summary>
	private const string RaisedKey = "raised";

	/// <summary>
	/// Stands for a volume that is not stored.
	/// </summary>
	private const int Nothing = -1;
	#endregion

	#region Public Methods
	/// <summary>
	/// Raises the volume when an alarm would be too soft.
	/// </summary>
	public void Raise()
	{
		// Left over when Android ended the app while an alarm rang.
		Restore();
		if (context.GetSystemService(Context.AudioService) is not AudioManager audio)
		{
			return;
		}

		var chosen = audio.GetStreamVolume(Stream.Alarm);
		if (AlarmVolume.RaiseTo(chosen, audio.GetStreamMaxVolume(Stream.Alarm)) is not { } raised)
		{
			return;
		}

		Store(chosen, raised);
		Set(audio, raised);
	}

	/// <summary>
	/// Puts the volume back, unless the person changed it while the alarm rang.
	/// </summary>
	public void Restore()
	{
		var stored = Open();
		var chosen = stored?.GetInt(ChosenKey, Nothing) ?? Nothing;
		var raised = stored?.GetInt(RaisedKey, Nothing) ?? Nothing;
		if (chosen == Nothing)
		{
			return;
		}

		if (context.GetSystemService(Context.AudioService) is AudioManager audio && audio.GetStreamVolume(Stream.Alarm) == raised)
		{
			Set(audio, chosen);
		}

		Store(Nothing, Nothing);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Sets the volume without showing the volume bar.
	/// </summary>
	/// <param name="audio">The audio service.</param>
	/// <param name="volume">The step.</param>
	private static void Set(AudioManager audio, int volume)
	{
		try
		{
			audio.SetStreamVolume(Stream.Alarm, volume, default(VolumeNotificationFlags));
		}
		catch (Java.Lang.SecurityException)
		{
			// Android refuses a change that would touch "Do not disturb". The volume then stays as it is.
			Android.Util.Log.Warn(AlarmIntents.Tag, "The alarm volume cannot be changed.");
		}
	}

	/// <summary>
	/// Opens the store, which can be read before the first unlock.
	/// </summary>
	/// <returns>The store, or null when Android gives none.</returns>
	private ISharedPreferences? Open() =>
		context.CreateDeviceProtectedStorageContext()?.GetSharedPreferences(FileName, FileCreationMode.Private);

	/// <summary>
	/// Stores what has to be put back.
	/// </summary>
	/// <param name="chosen">The volume the person chose.</param>
	/// <param name="raised">The volume it is raised to.</param>
	private void Store(int chosen, int raised)
	{
		using var editor = Open()?.Edit();
		editor?.PutInt(ChosenKey, chosen);
		editor?.PutInt(RaisedKey, raised);
		editor?.Apply();
	}
	#endregion
}
