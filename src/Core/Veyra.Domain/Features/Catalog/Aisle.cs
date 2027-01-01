namespace Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the shop aisle of an ingredient.
/// </summary>
public enum Aisle
{
	/// <summary>
	/// Fruit and vegetables.
	/// </summary>
	Produce = 0,

	/// <summary>
	/// Dairy and eggs.
	/// </summary>
	Dairy = 1,

	/// <summary>
	/// Meat.
	/// </summary>
	Meat = 2,

	/// <summary>
	/// Fish.
	/// </summary>
	Fish = 3,

	/// <summary>
	/// Bread and bakery.
	/// </summary>
	Bakery = 4,

	/// <summary>
	/// Dry and canned goods.
	/// </summary>
	Pantry = 5,

	/// <summary>
	/// Frozen goods.
	/// </summary>
	Frozen = 6,

	/// <summary>
	/// Drinks.
	/// </summary>
	Beverages = 7,

	/// <summary>
	/// Anything else.
	/// </summary>
	Other = 8,
}
