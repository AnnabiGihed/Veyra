namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names where a logged food came from.
/// </summary>
public enum FoodSource
{
	/// <summary>
	/// A meal of the person's meal plan.
	/// </summary>
	PlannedMeal = 0,

	/// <summary>
	/// A food of the shared catalogue.
	/// </summary>
	Food = 1,

	/// <summary>
	/// A food the person added.
	/// </summary>
	CustomFood = 2,

	/// <summary>
	/// A recipe, logged by servings.
	/// </summary>
	Recipe = 3,

	/// <summary>
	/// An entry typed in with its energy, without a catalogue item.
	/// </summary>
	QuickAdd = 4,
}
