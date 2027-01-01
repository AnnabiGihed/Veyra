namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The reference that selects the constant of the energy formula, and nothing else.
/// </summary>
public enum FormulaReference
{
	/// <summary>
	/// Calculate energy needs with the female reference values.
	/// </summary>
	Female = 0,

	/// <summary>
	/// Calculate energy needs with the male reference values.
	/// </summary>
	Male = 1,

	/// <summary>
	/// Calculate with values in between, when neither is chosen.
	/// </summary>
	Unspecified = 2,
}
