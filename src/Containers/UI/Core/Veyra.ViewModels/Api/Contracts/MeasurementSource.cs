namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Where a measurement came from.
/// </summary>
public enum MeasurementSource
{
	/// <summary>
	/// Typed in by the person.
	/// </summary>
	Manual = 0,

	/// <summary>
	/// Read from Health Connect.
	/// </summary>
	HealthConnect = 1,
}
