namespace Veyra.ViewModels.Api.Contracts;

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
	/// Milk products and eggs kept cold.
	/// </summary>
	Dairy = 1,

	/// <summary>
	/// Meat and poultry.
	/// </summary>
	Meat = 2,

	/// <summary>
	/// Fish and seafood.
	/// </summary>
	Fish = 3,

	/// <summary>
	/// Bread and pastry.
	/// </summary>
	Bakery = 4,

	/// <summary>
	/// Dry and tinned food kept at room temperature.
	/// </summary>
	Pantry = 5,

	/// <summary>
	/// Frozen food.
	/// </summary>
	Frozen = 6,

	/// <summary>
	/// Drinks.
	/// </summary>
	Beverages = 7,

	/// <summary>
	/// Anything that fits no other section.
	/// </summary>
	Other = 8,
}
