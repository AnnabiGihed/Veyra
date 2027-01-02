namespace Veyra.Mobile.Alarms;

using Android.Content;
using Android.Media;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Plays the sound of a ringing alarm with a rising volume. It plays the alarm sound of the phone, and the
///               sound of the app whenever that one is missing, cannot be read or stops.
/// </summary>
/// <param name="context">The context.</param>
public sealed class AlarmSound(Context context)
{
	#region Fields
	/// <summary>
	/// Keeps the alarm volume of the phone high enough.
	/// </summary>
	private readonly AlarmStreamVolume streamVolume = new(context);

	/// <summary>
	/// Plays the sound.
	/// </summary>
	private MediaPlayer? player;
	#endregion

	#region Public Methods
	/// <summary>
	/// Starts softly.
	/// </summary>
	public void Start()
	{
		Stop();
		streamVolume.Raise();
		player = PlayPhoneSound() ?? PlayOwnSound();
	}

	/// <summary>
	/// Raises the volume, and plays the sound of the app when nothing plays any more.
	/// </summary>
	/// <param name="elapsed">How long the alarm has been ringing.</param>
	public void Continue(TimeSpan elapsed)
	{
		if (player is not { } current || !IsPlaying(current))
		{
			Android.Util.Log.Warn(AlarmIntents.Tag, "The alarm sound stopped; the sound of the app replaces it.");
			player?.Release();
			player = PlayOwnSound();
		}

		var volume = VolumeRamp.At(elapsed);
		player?.SetVolume(volume, volume);
	}

	/// <summary>
	/// Stops the sound and puts the volume of the phone back.
	/// </summary>
	public void Stop()
	{
		player?.Release();
		player = null;
		streamVolume.Restore();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Says whether a sound plays.
	/// </summary>
	/// <param name="candidate">The player.</param>
	/// <returns>False also when the player failed.</returns>
	private static bool IsPlaying(MediaPlayer candidate)
	{
		try
		{
			return candidate.IsPlaying;
		}
		catch (Java.Lang.IllegalStateException)
		{
			return false;
		}
	}

	/// <summary>
	/// Plays one sound again and again as an alarm.
	/// </summary>
	/// <param name="open">Gives the player its sound.</param>
	/// <returns>The player, or null when the sound cannot be played.</returns>
	private static MediaPlayer? Play(Action<MediaPlayer> open)
	{
		var candidate = new MediaPlayer();
		try
		{
			using var attributes = new AudioAttributes.Builder();
			attributes.SetUsage(AudioUsageKind.Alarm);
			attributes.SetContentType(AudioContentType.Sonification);
			candidate.SetAudioAttributes(attributes.Build());
			open(candidate);
			candidate.Looping = true;
			candidate.Prepare();
			var volume = VolumeRamp.At(TimeSpan.Zero);
			candidate.SetVolume(volume, volume);
			candidate.Start();
			return candidate;
		}

		// Android documents no full list of what a player throws, and no failure may keep the alarm from its next sound.
		catch (Exception exception) when (exception is Java.Lang.Exception or IOException)
		{
			Android.Util.Log.Warn(AlarmIntents.Tag, $"An alarm sound cannot be played: {exception.GetType().Name}.");
			candidate.Release();
			return null;
		}
	}

	/// <summary>
	/// Plays the alarm sound the person chose for the phone.
	/// </summary>
	/// <returns>The player, or null when the phone has no alarm sound or it cannot be played.</returns>
	private MediaPlayer? PlayPhoneSound()
	{
		// The default address always exists, also when the person chose "None", which would play nothing.
		if (RingtoneManager.GetActualDefaultRingtoneUri(context, RingtoneType.Alarm) is null
			|| RingtoneManager.GetDefaultUri(RingtoneType.Alarm) is not { } sound)
		{
			return null;
		}

		return Play(candidate => candidate.SetDataSource(context, sound));
	}

	/// <summary>
	/// Plays the sound that is part of the app.
	/// </summary>
	/// <returns>The player, or null when Android cannot play at all.</returns>
	private MediaPlayer? PlayOwnSound()
	{
		using var sound = context.Resources?.OpenRawResourceFd(Resource.Raw.alarm);
		return sound is null ? null : Play(candidate => candidate.SetDataSource(sound));
	}
	#endregion
}
