namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Lets the person tap the weekdays that count, Monday first, in one row.
/// </summary>
public sealed partial class DayChips
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the culture that names the days.
	/// </summary>
	[Inject]
	private ILocalizer Words { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the name of the group.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Label { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the chosen days.
	/// </summary>
	[Parameter]
	public IEnumerable<DayOfWeek> Values { get; set; } = [];

	/// <summary>
	/// Gets or sets what receives the chosen days after a change.
	/// </summary>
	[Parameter]
	public EventCallback<IEnumerable<DayOfWeek>> ValuesChanged { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the choice is locked.
	/// </summary>
	[Parameter]
	public bool IsDisabled { get; set; }

	/// <summary>
	/// Gets or sets further classes of the group.
	/// </summary>
	[Parameter]
	public string? Class { get; set; }
	#endregion

	#region Properties
	/// <summary>
	/// Gets the weekdays with the short names that fit in one row.
	/// </summary>
	private IEnumerable<Choice<DayOfWeek>> ShortDayChoices => Enum.GetValues<DayOfWeek>()
		.OrderBy(day => day == DayOfWeek.Sunday)
		.Select(day => new Choice<DayOfWeek>(day, Words.Culture.DateTimeFormat.GetAbbreviatedDayName(day).TrimEnd('.')));
	#endregion
}
