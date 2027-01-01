namespace Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for allergies, diets, disliked ingredients and the time to cook.
/// </summary>
public partial class MealPreferencesPanels
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether a saved meal eaten out is one this version does not know, which a change would drop.
	/// </summary>
	private bool IsEatingOutLocked => Model.Form.EatingOut.Contains(-1);
	#endregion
}
