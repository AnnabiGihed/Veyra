namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Edits the sleep profile, with one set of work hours for the whole week and exceptions per day, and reviews
///              the plan it leads to before it is confirmed.
/// </summary>
public partial class Sleep
{
	#region Constants
	/// <summary>
	/// The minutes of an hour.
	/// </summary>
	private const int MinutesPerHour = 60;
	#endregion

	#region Fields
	/// <summary>
	/// The heading of the proposal, which takes the focus when a proposal appears.
	/// </summary>
	private ElementReference reviewHeading;

	/// <summary>
	/// Tells whether the proposal on the screen was already brought into view.
	/// </summary>
	private bool isReviewShown;
	#endregion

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

	#region Lifecycle Methods
	/// <summary>
	/// Brings a new proposal into view: it replaces a long form, so the person would otherwise land at its end.
	/// </summary>
	/// <param name="firstRender">Whether this is the first time; not used.</param>
	/// <returns>A task that completes when the heading has the focus.</returns>
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		var isShown = Model.Proposal is not null && Model.State == ScreenState.Ready;
		if (isShown == isReviewShown)
		{
			return;
		}

		isReviewShown = isShown;
		if (isShown)
		{
			await reviewHeading.FocusAsync();
		}
	}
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

	/// <summary>
	/// Writes a length of time in hours and minutes.
	/// </summary>
	/// <param name="minutes">The length in minutes.</param>
	/// <returns>The text.</returns>
	private string Duration(int minutes) => F("Common.HoursMinutes", minutes / MinutesPerHour, minutes % MinutesPerHour);
	#endregion
}
