namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : How active a person says an ordinary week is.
/// </summary>
public enum ActivityLevel
{
	/// <summary>
	/// Mostly sitting, with little exercise.
	/// </summary>
	Sedentary = 0,

	/// <summary>
	/// Some movement or light exercise a few days a week.
	/// </summary>
	Light = 1,

	/// <summary>
	/// Regular exercise on several days a week.
	/// </summary>
	Moderate = 2,

	/// <summary>
	/// Heavy exercise or physical work on most days.
	/// </summary>
	High = 3,
}
