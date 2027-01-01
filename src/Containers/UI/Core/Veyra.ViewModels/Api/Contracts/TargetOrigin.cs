namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What determined a target.
/// </summary>
public enum TargetOrigin
{
	/// <summary>
	/// Worked out from the health profile and goal.
	/// </summary>
	Calculated = 0,

	/// <summary>
	/// Set from professional guidance.
	/// </summary>
	Professional = 1,
}
