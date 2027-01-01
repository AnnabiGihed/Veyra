namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Where a measurement came from.
/// </summary>
public enum MeasurementSource
{
	/// <summary>
	/// Typed by the person.
	/// </summary>
	Manual = 0,

	/// <summary>
	/// Imported from Health Connect.
	/// </summary>
	HealthConnect = 1,
}
