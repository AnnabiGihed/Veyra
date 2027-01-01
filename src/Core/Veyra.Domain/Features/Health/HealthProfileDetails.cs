namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds what a person declares about the body for the calculations.
/// </summary>
/// <param name="BirthDate">The date of birth.</param>
/// <param name="FormulaReference">The reference of the energy formula.</param>
/// <param name="HeightCm">The height in centimetres.</param>
/// <param name="ActivityLevel">The usual activity.</param>
/// <param name="WaistCm">The waist in centimetres, if given.</param>
/// <param name="Concerns">The declared conditions.</param>
public sealed record HealthProfileDetails(
	DateOnly BirthDate,
	FormulaReference FormulaReference,
	int HeightCm,
	ActivityLevel ActivityLevel,
	int? WaistCm,
	HealthConcern Concerns);
