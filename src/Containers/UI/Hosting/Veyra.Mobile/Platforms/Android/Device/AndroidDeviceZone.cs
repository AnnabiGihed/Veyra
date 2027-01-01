namespace Veyra.Mobile.Device;

using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the zone from Java, which follows a change at once while .NET keeps its local zone cached.
/// </summary>
public sealed class AndroidDeviceZone : IDeviceZone
{
	#region Properties
	/// <inheritdoc />
	public string TimeZoneId => Java.Util.TimeZone.Default?.ID ?? TimeZoneInfo.Local.Id;
	#endregion
}
