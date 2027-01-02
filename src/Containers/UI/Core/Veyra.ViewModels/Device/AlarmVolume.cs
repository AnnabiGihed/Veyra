namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Decides whether the alarm volume of the phone is too low to wake the person, and how far it is raised.
/// </summary>
public static class AlarmVolume
{
	#region Constants
	/// <summary>
	/// The share of the highest volume that an alarm needs at least.
	/// </summary>
	private const double LeastShare = 0.5d;
	#endregion

	#region Public Methods
	/// <summary>
	/// Finds the volume an alarm needs.
	/// </summary>
	/// <param name="current">The alarm volume of the phone, in the steps of the phone.</param>
	/// <param name="highest">The highest step.</param>
	/// <returns>The step to raise to, or <see langword="null"/> when the alarm is loud enough already.</returns>
	public static int? RaiseTo(int current, int highest)
	{
		var least = (int)Math.Ceiling(highest * LeastShare);
		return current < least ? least : null;
	}
	#endregion
}
