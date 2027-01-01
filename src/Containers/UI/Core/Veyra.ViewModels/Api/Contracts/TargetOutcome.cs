namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Whether numbers could be calculated.
/// </summary>
public enum TargetOutcome
{
	/// <summary>
	/// A target can be offered.
	/// </summary>
	Eligible = 0,

	/// <summary>
	/// The app must not offer a target to this person.
	/// </summary>
	Ineligible = 1,

	/// <summary>
	/// The goal cannot be reached within safe limits.
	/// </summary>
	Infeasible = 2,
}
