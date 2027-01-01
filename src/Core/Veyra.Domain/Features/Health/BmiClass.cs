namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : An explanatory class of the body mass index; information only.
/// </summary>
public enum BmiClass
{
	/// <summary>
	/// Below the lower boundary.
	/// </summary>
	Underweight = 0,

	/// <summary>
	/// Between the lower and the overweight boundary.
	/// </summary>
	Normal = 1,

	/// <summary>
	/// Between the overweight and the obesity boundary.
	/// </summary>
	Overweight = 2,

	/// <summary>
	/// At or above the obesity boundary.
	/// </summary>
	Obese = 3,
}
