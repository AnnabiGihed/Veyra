namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A health profile as the apps see it.
/// </summary>
/// <param name="BirthDate">Used to work out the age.</param>
/// <param name="FormulaReference">Which reference values the energy estimate uses.</param>
/// <param name="HeightCm">Body height in centimetres.</param>
/// <param name="ActivityLevel">How active an ordinary week is.</param>
/// <param name="WaistCm">Waist circumference in centimetres, or <see langword="null"/>.</param>
/// <param name="Concerns">The declared conditions.</param>
/// <param name="Version">The version for the next change.</param>
public sealed record HealthProfileView(
	DateOnly BirthDate,
	FormulaReference FormulaReference,
	int HeightCm,
	ActivityLevel ActivityLevel,
	int? WaistCm,
	IReadOnlyList<HealthConcern> Concerns,
	int Version);
