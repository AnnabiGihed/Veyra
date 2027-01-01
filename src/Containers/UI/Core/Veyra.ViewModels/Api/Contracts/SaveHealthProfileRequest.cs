namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the declared health details.
/// </summary>
/// <param name="BirthDate">Used to work out the age.</param>
/// <param name="FormulaReference">Which reference values the energy estimate uses.</param>
/// <param name="HeightCm">Body height in centimetres.</param>
/// <param name="ActivityLevel">How active an ordinary week is.</param>
/// <param name="WaistCm">Waist circumference in centimetres, or <see langword="null"/>.</param>
/// <param name="Concerns">The declared conditions; empty when none.</param>
/// <param name="ExpectedVersion">The version that was read; zero for the first save.</param>
public sealed record SaveHealthProfileRequest(
	DateOnly BirthDate,
	FormulaReference FormulaReference,
	int HeightCm,
	ActivityLevel ActivityLevel,
	int? WaistCm,
	IReadOnlyList<HealthConcern> Concerns,
	int ExpectedVersion);
