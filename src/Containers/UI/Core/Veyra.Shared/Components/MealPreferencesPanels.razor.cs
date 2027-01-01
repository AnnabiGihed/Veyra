namespace Veyra.Shared.Components;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for allergies, diets, disliked ingredients and the time to cook.
/// </summary>
public partial class MealPreferencesPanels
{
	#region Properties
	/// <summary>
	/// Gets every meal of every weekday, Monday first, to pick the ones eaten out.
	/// </summary>
	private IEnumerable<Choice<int>> Slots => Weekdays.SelectMany(day => Choices<MealKind>()
		.Select(kind => new Choice<int>(MealPreferencesForm.Slot(day.Value, kind.Value), $"{day.Text}, {kind.Text}")));
	#endregion
}
