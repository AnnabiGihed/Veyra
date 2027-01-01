namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Whether numbers could be calculated.
/// </summary>
public enum TargetOutcome
{
	/// <summary>
	/// Numbers were calculated.
	/// </summary>
	Eligible = 0,

	/// <summary>
	/// Automatic targets are not offered; consult a professional.
	/// </summary>
	Ineligible = 1,

	/// <summary>
	/// The goal cannot be met within the limits.
	/// </summary>
	Infeasible = 2,
}
