namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;
using Veyra.Shared.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the meal preferences form and, when a save failed, which allergies still apply.
/// </summary>
public partial class MealPreferences
{
	#region Properties
	/// <summary>
	/// Gets the allergies the server holds, as words.
	/// </summary>
	private string SavedList => Model.SavedAllergies.Count == 0 ? T("Common.None") : string.Join(", ", Model.SavedAllergies.Select(N));

	/// <summary>
	/// Gets the alert shown while the last save did not reach the server.
	/// </summary>
	private RenderFragment NotSaved => builder =>
	{
		builder.OpenElement(0, "div");
		builder.AddAttribute(1, "class", "vy-allergy-alert vy-not-saved");
		builder.AddAttribute(2, "role", "alert");
		builder.AddContent(3, F("MealPrefs.NotSaved", SavedList));
		builder.CloseElement();
	};

	/// <summary>
	/// Gets every meal of every weekday, Monday first, to pick the ones eaten out.
	/// </summary>
	private IEnumerable<Choice<int>> Slots => Weekdays.SelectMany(day => Choices<MealKind>()
		.Select(kind => new Choice<int>(MealPreferencesForm.Slot(day.Value, kind.Value), $"{day.Text}, {kind.Text}")));
	#endregion
}
