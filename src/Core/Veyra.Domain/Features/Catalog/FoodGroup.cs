namespace Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The closed set of food groups that professional guidance can ask to avoid. The values are persisted, so they
///               only gain members.
/// </summary>
public enum FoodGroup
{
	/// <summary>
	/// Milk and what is made of it.
	/// </summary>
	Dairy = 0,

	/// <summary>
	/// Meat of mammals other than pig.
	/// </summary>
	RedMeat = 1,

	/// <summary>
	/// Pig meat.
	/// </summary>
	Pork = 2,

	/// <summary>
	/// Meat of birds.
	/// </summary>
	Poultry = 3,

	/// <summary>
	/// Fish.
	/// </summary>
	Fish = 4,

	/// <summary>
	/// Crustaceans and molluscs.
	/// </summary>
	Shellfish = 5,

	/// <summary>
	/// Eggs.
	/// </summary>
	Egg = 6,

	/// <summary>
	/// Soya and what is made of it.
	/// </summary>
	Soy = 7,

	/// <summary>
	/// Tree nuts.
	/// </summary>
	Nuts = 8,

	/// <summary>
	/// Pulses, soya and peanuts.
	/// </summary>
	Legumes = 9,

	/// <summary>
	/// Grapefruit.
	/// </summary>
	Grapefruit = 10,

	/// <summary>
	/// Food that holds alcohol, also from fermentation.
	/// </summary>
	Alcohol = 11,

	/// <summary>
	/// Organ meat.
	/// </summary>
	Offal = 12,

	/// <summary>
	/// Food with sugar added to it.
	/// </summary>
	AddedSugar = 13,
}
