namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how loud a ringing alarm is: it starts softly and rises to full volume.
/// </summary>
public static class VolumeRamp
{
	#region Constants
	/// <summary>
	/// The share of the alarm stream volume at which an alarm starts to ring.
	/// </summary>
	private const float Start = 0.1f;

	/// <summary>
	/// The full volume of the alarm stream.
	/// </summary>
	private const float Full = 1f;

	/// <summary>
	/// How many seconds the rise takes.
	/// </summary>
	private const double Seconds = 60d;
	#endregion

	#region Public Methods
	/// <summary>
	/// Computes the volume.
	/// </summary>
	/// <param name="elapsed">How long the alarm has been ringing.</param>
	/// <returns>A factor between 0 and 1 of the alarm stream volume.</returns>
	public static float At(TimeSpan elapsed) =>
		Start + ((Full - Start) * (float)Math.Clamp(elapsed.TotalSeconds / Seconds, 0d, 1d));
	#endregion
}
