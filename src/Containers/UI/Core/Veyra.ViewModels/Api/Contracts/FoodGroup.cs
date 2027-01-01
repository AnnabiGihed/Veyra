namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The closed set of food groups that professional guidance can ask to avoid. The values are persisted, so they
///               only gain members.
/// </summary>
public enum FoodGroup
{
	/// <summary>
	/// Milk products.
	/// </summary>
	Dairy = 0,

	/// <summary>
	/// Beef, veal, lamb and similar meat.
	/// </summary>
	RedMeat = 1,

	/// <summary>
	/// Pig meat.
	/// </summary>
	Pork = 2,

	/// <summary>
	/// Chicken, turkey and other birds.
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
	/// Soya products.
	/// </summary>
	Soy = 7,

	/// <summary>
	/// Tree nuts.
	/// </summary>
	Nuts = 8,

	/// <summary>
	/// Beans, lentils and peas.
	/// </summary>
	Legumes = 9,

	/// <summary>
	/// Grapefruit, which affects some medicines.
	/// </summary>
	Grapefruit = 10,

	/// <summary>
	/// Drinks and dishes with alcohol.
	/// </summary>
	Alcohol = 11,

	/// <summary>
	/// Organ meat such as liver.
	/// </summary>
	Offal = 12,

	/// <summary>
	/// Sugar added during preparation.
	/// </summary>
	AddedSugar = 13,
}
