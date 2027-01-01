namespace Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says when a routine task may be done. Values are stored, so new ones are only appended.
/// </summary>
public enum RoutinePlacement
{
	/// <summary>
	/// After waking.
	/// </summary>
	Morning = 0,

	/// <summary>
	/// The evening before the plan date.
	/// </summary>
	Evening = 1,

	/// <summary>
	/// The planner chooses.
	/// </summary>
	Either = 2,
}
