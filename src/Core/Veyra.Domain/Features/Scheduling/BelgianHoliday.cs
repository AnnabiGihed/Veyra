namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the legal holidays of Belgium.
/// </summary>
public enum BelgianHoliday
{
	/// <summary>
	/// The first of January.
	/// </summary>
	NewYear = 0,

	/// <summary>
	/// The Monday after Easter.
	/// </summary>
	EasterMonday = 1,

	/// <summary>
	/// The first of May.
	/// </summary>
	LabourDay = 2,

	/// <summary>
	/// Thirty-nine days after Easter.
	/// </summary>
	Ascension = 3,

	/// <summary>
	/// Fifty days after Easter.
	/// </summary>
	WhitMonday = 4,

	/// <summary>
	/// The twenty-first of July.
	/// </summary>
	NationalDay = 5,

	/// <summary>
	/// The fifteenth of August.
	/// </summary>
	Assumption = 6,

	/// <summary>
	/// The first of November.
	/// </summary>
	AllSaints = 7,

	/// <summary>
	/// The eleventh of November.
	/// </summary>
	Armistice = 8,

	/// <summary>
	/// The twenty-fifth of December.
	/// </summary>
	Christmas = 9,
}
