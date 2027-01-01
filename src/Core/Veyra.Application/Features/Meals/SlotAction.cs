namespace Veyra.Application.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names what a person does with one meal of the week in force.
/// </summary>
public enum SlotAction
{
	/// <summary>
	/// Cook another recipe.
	/// </summary>
	Swap = 0,

	/// <summary>
	/// Keep the meal through regeneration.
	/// </summary>
	Lock = 1,

	/// <summary>
	/// Let regeneration replace it again.
	/// </summary>
	Unlock = 2,

	/// <summary>
	/// Eat elsewhere.
	/// </summary>
	EatOut = 3,

	/// <summary>
	/// Leave the meal out.
	/// </summary>
	Skip = 4,

	/// <summary>
	/// Cook after all.
	/// </summary>
	Cook = 5,
}
