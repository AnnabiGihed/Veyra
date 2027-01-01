namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a diet an ingredient suits.
/// </summary>
public enum DietTag
{
	/// <summary>
	/// No meat or fish.
	/// </summary>
	Vegetarian = 0,

	/// <summary>
	/// No animal products at all.
	/// </summary>
	Vegan = 1,

	/// <summary>
	/// No meat; fish is allowed.
	/// </summary>
	Pescatarian = 2,

	/// <summary>
	/// Food permitted under Islamic law.
	/// </summary>
	Halal = 3,

	/// <summary>
	/// Food permitted under Jewish dietary law.
	/// </summary>
	Kosher = 4,

	/// <summary>
	/// No lactose.
	/// </summary>
	LactoseFree = 5,

	/// <summary>
	/// No gluten.
	/// </summary>
	GlutenFree = 6,
}
