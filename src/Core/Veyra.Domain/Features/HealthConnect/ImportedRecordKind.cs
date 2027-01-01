namespace Veyra.Domain.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the kind of an imported record a person can delete.
/// </summary>
public enum ImportedRecordKind
{
	/// <summary>
	/// A weight.
	/// </summary>
	Weight = 0,

	/// <summary>
	/// A logged night.
	/// </summary>
	Sleep = 1,

	/// <summary>
	/// A workout.
	/// </summary>
	Workout = 2,
}
