namespace Veyra.Shared.Components;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for the work week, the trip to work and the sleep need.
/// </summary>
public partial class SleepProfilePanels
{
	#region Properties
	/// <summary>
	/// Gets the weekdays that are worked.
	/// </summary>
	private IEnumerable<WorkDayForm> WorkedDays => Model.Form.Days.Where(day => day.IsWorked);

	/// <summary>
	/// Gets the places a worked day can have; a day without work is not chosen in the first place.
	/// </summary>
	private IEnumerable<Choice<WorkLocation>> Places => Choices<WorkLocation>().Where(place => place.Value != WorkLocation.None);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Writes where and when a day is worked.
	/// </summary>
	/// <param name="hours">The hours that count for the day.</param>
	/// <returns>The text.</returns>
	private string Describe(WorkHours hours) => hours is { Start: { } start, End: { } end }
		? F("Sleep.Hours", N(hours.Location), Clock(start), Clock(end))
		: F("Sleep.HoursMissing", N(hours.Location));
	#endregion
}
