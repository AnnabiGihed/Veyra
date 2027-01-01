namespace Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a diet an ingredient suits.
/// </summary>
public enum DietTag
{
	/// <summary>
	/// Suits a vegetarian diet.
	/// </summary>
	Vegetarian = 0,

	/// <summary>
	/// Suits a vegan diet.
	/// </summary>
	Vegan = 1,

	/// <summary>
	/// Suits a diet with fish but no meat.
	/// </summary>
	Pescatarian = 2,

	/// <summary>
	/// Suits a halal diet.
	/// </summary>
	Halal = 3,

	/// <summary>
	/// Suits a kosher diet.
	/// </summary>
	Kosher = 4,

	/// <summary>
	/// Holds no lactose.
	/// </summary>
	LactoseFree = 5,

	/// <summary>
	/// Holds no gluten.
	/// </summary>
	GlutenFree = 6,
}
