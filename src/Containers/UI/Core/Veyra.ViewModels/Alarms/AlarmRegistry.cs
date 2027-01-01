namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the persisted map of what is registered on the phone.
/// </summary>
/// <param name="Revision">The schedule revision last applied.</param>
/// <param name="NextRequestCode">The next request code to try.</param>
/// <param name="Alarms">The registered alarms.</param>
public sealed record AlarmRegistry(int Revision, int NextRequestCode, IReadOnlyList<RegisteredAlarm> Alarms)
{
	#region Static Instances
	/// <summary>
	/// A phone with nothing registered.
	/// </summary>
	public static readonly AlarmRegistry Empty = new(0, 1, []);
	#endregion
}
