namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : An explanatory class of the body mass index; information only.
/// </summary>
public enum BmiClass
{
	/// <summary>
	/// A body mass index under 18.5.
	/// </summary>
	Underweight = 0,

	/// <summary>
	/// A body mass index from 18.5 up to 25.
	/// </summary>
	Normal = 1,

	/// <summary>
	/// A body mass index from 25 up to 30.
	/// </summary>
	Overweight = 2,

	/// <summary>
	/// A body mass index of 30 or more.
	/// </summary>
	Obese = 3,
}
