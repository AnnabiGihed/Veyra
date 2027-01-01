namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Explains why a meal looks as it does.
/// </summary>
public enum SlotReason
{
	/// <summary>
	/// Eaten from what an earlier meal left.
	/// </summary>
	Leftover = 0,

	/// <summary>
	/// Cooked together with other meals.
	/// </summary>
	BatchCooked = 1,

	/// <summary>
	/// Taken from the freezer.
	/// </summary>
	FromFreezer = 2,

	/// <summary>
	/// An ingredient was replaced.
	/// </summary>
	Substituted = 3,

	/// <summary>
	/// An optional ingredient is left out.
	/// </summary>
	OptionalOmitted = 4,

	/// <summary>
	/// A locked meal had to be let go because it no longer fits.
	/// </summary>
	LockReleased = 5,

	/// <summary>
	/// Chosen for a cuisine the person likes.
	/// </summary>
	PreferredCuisine = 6,

	/// <summary>
	/// Uses food already at home.
	/// </summary>
	UsesPantry = 7,

	/// <summary>
	/// Shares ingredients with other meals of the week.
	/// </summary>
	ReusesIngredients = 8,
}
