namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says whether Health Connect can be read.
/// </summary>
public enum HealthConnectAvailability
{
	/// <summary>
	/// This build or phone has no Health Connect.
	/// </summary>
	NotAvailable = 0,

	/// <summary>
	/// Health Connect exists but access was not granted.
	/// </summary>
	PermissionNeeded = 1,

	/// <summary>
	/// Records can be read.
	/// </summary>
	Ready = 2,
}
