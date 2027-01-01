namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Explains why a meal looks as it does.
/// </summary>
public enum SlotReason
{
	/// <summary>
	/// Eaten from an earlier cooking.
	/// </summary>
	Leftover = 0,

	/// <summary>
	/// Cooked ahead in the batch session.
	/// </summary>
	BatchCooked = 1,

	/// <summary>
	/// Kept in the freezer until then.
	/// </summary>
	FromFreezer = 2,

	/// <summary>
	/// An ingredient was replaced by a substitute.
	/// </summary>
	Substituted = 3,

	/// <summary>
	/// An optional ingredient was left out.
	/// </summary>
	OptionalOmitted = 4,

	/// <summary>
	/// A kept meal was replaced because it no longer met a safety or availability rule.
	/// </summary>
	LockReleased = 5,

	/// <summary>
	/// The cooking tradition is a preferred one.
	/// </summary>
	PreferredCuisine = 6,

	/// <summary>
	/// Uses what the pantry holds.
	/// </summary>
	UsesPantry = 7,

	/// <summary>
	/// Shares ingredients with other meals of the week.
	/// </summary>
	ReusesIngredients = 8,
}
