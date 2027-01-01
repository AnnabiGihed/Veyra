namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The reference that selects the constant of the energy formula, and nothing else.
/// </summary>
public enum FormulaReference
{
	/// <summary>
	/// The female reference.
	/// </summary>
	Female = 0,

	/// <summary>
	/// The male reference.
	/// </summary>
	Male = 1,

	/// <summary>
	/// No reference; the midpoint constant and the higher intake floor apply.
	/// </summary>
	Unspecified = 2,
}
