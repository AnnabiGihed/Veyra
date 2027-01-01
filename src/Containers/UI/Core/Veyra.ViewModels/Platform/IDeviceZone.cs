namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the time zone the phone is in; the instant itself comes from TimeProvider.
/// </summary>
public interface IDeviceZone
{
	#region Properties
	/// <summary>
	/// Gets the IANA identifier of the phone's zone, such as Europe/Brussels.
	/// </summary>
	string TimeZoneId { get; }
	#endregion
}
