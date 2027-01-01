namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a diet that an ingredient fits.
/// </summary>
public enum DietTag
{
	/// <summary>
	/// Vegetarian.
	/// </summary>
	Vegetarian = 0,

	/// <summary>
	/// Vegan.
	/// </summary>
	Vegan = 1,

	/// <summary>
	/// Pescatarian.
	/// </summary>
	Pescatarian = 2,

	/// <summary>
	/// Halal.
	/// </summary>
	Halal = 3,

	/// <summary>
	/// Kosher.
	/// </summary>
	Kosher = 4,

	/// <summary>
	/// Lactose free.
	/// </summary>
	LactoseFree = 5,

	/// <summary>
	/// Gluten free.
	/// </summary>
	GlutenFree = 6,
}
