namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Names the ages that share one published range of sleep. Younger children are not covered.
/// </summary>
public enum SleepAgeGroup
{
	/// <summary>
	/// 13 to 17 years.
	/// </summary>
	Teenager = 0,

	/// <summary>
	/// 18 to 64 years.
	/// </summary>
	Adult = 1,

	/// <summary>
	/// 65 years and older.
	/// </summary>
	Senior = 2,
}
