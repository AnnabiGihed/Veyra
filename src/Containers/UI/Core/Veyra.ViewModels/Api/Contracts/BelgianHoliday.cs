namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the legal holidays of Belgium.
/// </summary>
public enum BelgianHoliday
{
	/// <summary>
	/// 1 January.
	/// </summary>
	NewYear = 0,

	/// <summary>
	/// The Monday after Easter.
	/// </summary>
	EasterMonday = 1,

	/// <summary>
	/// 1 May.
	/// </summary>
	LabourDay = 2,

	/// <summary>
	/// Ascension Day, 39 days after Easter.
	/// </summary>
	Ascension = 3,

	/// <summary>
	/// The Monday after Pentecost.
	/// </summary>
	WhitMonday = 4,

	/// <summary>
	/// 21 July, the Belgian national day.
	/// </summary>
	NationalDay = 5,

	/// <summary>
	/// 15 August.
	/// </summary>
	Assumption = 6,

	/// <summary>
	/// 1 November.
	/// </summary>
	AllSaints = 7,

	/// <summary>
	/// 11 November.
	/// </summary>
	Armistice = 8,

	/// <summary>
	/// 25 December.
	/// </summary>
	Christmas = 9,
}
