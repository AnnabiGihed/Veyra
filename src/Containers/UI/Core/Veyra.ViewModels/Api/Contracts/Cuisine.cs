namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the cooking tradition of a recipe.
/// </summary>
public enum Cuisine
{
	/// <summary>
	/// Belgian cooking.
	/// </summary>
	Belgian = 0,

	/// <summary>
	/// French cooking.
	/// </summary>
	French = 1,

	/// <summary>
	/// Italian cooking.
	/// </summary>
	Italian = 2,

	/// <summary>
	/// Cooking from around the Mediterranean.
	/// </summary>
	Mediterranean = 3,

	/// <summary>
	/// East and South-East Asian cooking.
	/// </summary>
	Asian = 4,

	/// <summary>
	/// Cooking from the Middle East.
	/// </summary>
	MiddleEastern = 5,

	/// <summary>
	/// Indian cooking.
	/// </summary>
	Indian = 6,

	/// <summary>
	/// Mexican cooking.
	/// </summary>
	Mexican = 7,

	/// <summary>
	/// A kitchen that fits none of the others.
	/// </summary>
	Other = 8,
}
