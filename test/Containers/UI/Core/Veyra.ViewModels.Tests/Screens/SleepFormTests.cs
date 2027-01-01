namespace Veyra.ViewModels.Tests.Screens;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that work hours are entered once for the whole week and that only exceptions have hours of their own.
/// </summary>
public sealed class SleepFormTests
{
	#region Static Instances
	/// <summary>
	/// When the usual work day starts.
	/// </summary>
	private static readonly TimeOnly Start = new(9, 0);

	/// <summary>
	/// When the usual work day ends.
	/// </summary>
	private static readonly TimeOnly End = new(17, 30);

	/// <summary>
	/// When the exceptional day ends.
	/// </summary>
	private static readonly TimeOnly EarlyEnd = new(12, 0);
	#endregion

	#region Usual Hours Tests
	/// <summary>
	/// Verifies that hours entered once are sent for every work day, and none for the weekend.
	/// </summary>
	[Fact]
	public void ToRequest_UsualHoursEnteredOnce_SendsThemForEveryWorkDay()
	{
		var form = NewWeek();

		var days = form.ToRequest().Days;

		Assert.Equal(5, days.Count(day => day is { Location: WorkLocation.OnSite } && day.Start == Start && day.End == End));
		Assert.All(days.Where(day => day.Day is DayOfWeek.Saturday or DayOfWeek.Sunday), day => Assert.Equal(WorkLocation.None, day.Location));
	}

	/// <summary>
	/// Verifies that a day added to the week takes the usual hours.
	/// </summary>
	[Fact]
	public void SetWorkedDays_DayAdded_FollowsUsualHours()
	{
		var form = NewWeek();

		form.SetWorkedDays([DayOfWeek.Monday, DayOfWeek.Saturday]);

		Assert.Equal(new WorkHours(DayOfWeek.Saturday, WorkLocation.OnSite, Start, End), form.HoursOf(Day(form, DayOfWeek.Saturday)));
		Assert.Equal(WorkLocation.None, form.HoursOf(Day(form, DayOfWeek.Tuesday)).Location);
	}

	/// <summary>
	/// Verifies that a week without hours is not complete, so that it cannot be sent.
	/// </summary>
	[Fact]
	public void IsComplete_UsualHoursMissing_ReturnsFalse()
	{
		var form = SleepForm.From(null);
		form.CommuteMinutes = 30;

		Assert.False(form.IsComplete());
	}
	#endregion

	#region Exception Tests
	/// <summary>
	/// Verifies that a day with its own hours keeps them when the usual hours change.
	/// </summary>
	[Fact]
	public void HoursOf_OwnHoursThenUsualChange_KeepsOwnHours()
	{
		var form = NewWeek();
		var friday = Day(form, DayOfWeek.Friday);
		friday.UseOwnHours(form.HoursOf(friday));
		friday.End = EarlyEnd;

		form.UsualEnd = End.AddHours(1);

		Assert.Equal(EarlyEnd, form.HoursOf(friday).End);
		Assert.Equal(End.AddHours(1), form.HoursOf(Day(form, DayOfWeek.Monday)).End);
	}

	/// <summary>
	/// Verifies that a day goes back to the usual hours.
	/// </summary>
	[Fact]
	public void UseUsualHours_AfterOwnHours_FollowsUsualHoursAgain()
	{
		var form = NewWeek();
		var friday = Day(form, DayOfWeek.Friday);
		friday.UseOwnHours(new WorkHours(DayOfWeek.Friday, WorkLocation.Remote, Start, EarlyEnd));

		friday.UseUsualHours();

		Assert.Equal(new WorkHours(DayOfWeek.Friday, WorkLocation.OnSite, Start, End), form.HoursOf(friday));
	}

	/// <summary>
	/// Verifies that a saved week is read back as the hours most days share, with the other day as the exception.
	/// </summary>
	[Fact]
	public void From_SavedWeekWithOneShortDay_FindsUsualHoursAndException()
	{
		var saved = NewWeek();
		Day(saved, DayOfWeek.Monday).UseOwnHours(new WorkHours(DayOfWeek.Monday, WorkLocation.Remote, Start, EarlyEnd));

		var form = SleepForm.From(Save(saved));

		Assert.Equal((Start, End), (form.UsualStart, form.UsualEnd));
		Assert.Equal(DayOfWeek.Monday, Assert.Single(form.Days, day => day.HasOwnHours).Day);
		Assert.Equal(saved.ToRequest().Days, form.ToRequest().Days);
	}

	/// <summary>
	/// Verifies that the usual hours stay the usual ones after a save, even when more days are exceptions.
	/// </summary>
	[Fact]
	public void From_MostDaysAreExceptions_KeepsEarlierUsualHours()
	{
		var earlier = NewWeek();
		foreach (var day in new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday })
		{
			Day(earlier, day).UseOwnHours(new WorkHours(day, WorkLocation.OnSite, Start, EarlyEnd));
		}

		var form = SleepForm.From(Save(earlier), earlier);

		Assert.Equal(End, form.UsualEnd);
		Assert.Equal(3, form.Days.Count(day => day.HasOwnHours));
	}

	/// <summary>
	/// Verifies that a location this version does not know stays with its own day.
	/// </summary>
	[Fact]
	public void From_UnknownLocation_StaysAnException()
	{
		const WorkLocation Unknown = (WorkLocation)99;
		var saved = NewWeek();
		saved.SetWorkedDays([DayOfWeek.Monday]);
		Day(saved, DayOfWeek.Monday).UseOwnHours(new WorkHours(DayOfWeek.Monday, Unknown, Start, End));

		var form = SleepForm.From(Save(saved));

		Assert.Equal(WorkLocation.OnSite, form.UsualLocation);
		Assert.Equal(Unknown, form.HoursOf(Day(form, DayOfWeek.Monday)).Location);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a new profile whose usual hours and commute are filled in.
	/// </summary>
	/// <returns>A complete form with Monday to Friday worked.</returns>
	private static SleepForm NewWeek()
	{
		var form = SleepForm.From(null);
		form.UsualStart = Start;
		form.UsualEnd = End;
		form.CommuteMinutes = 30;
		return form;
	}

	/// <summary>
	/// Gets one weekday of a form.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <param name="day">The weekday.</param>
	/// <returns>The editable day.</returns>
	private static WorkDayForm Day(SleepForm form, DayOfWeek day) => form.Days.Single(candidate => candidate.Day == day);

	/// <summary>
	/// Answers a form as the server would after saving it.
	/// </summary>
	/// <param name="form">A complete form.</param>
	/// <returns>The saved profile.</returns>
	private static SleepProfileView Save(SleepForm form) => new(
		1,
		new SleepSettings(
			form.Days.Select(form.HoursOf).ToList(), form.CommuteMode, 30, form.ArrivalBufferMinutes, form.VariabilityBufferMinutes, form.SleepNeedMinutes ?? 0,
			form.SleepOnsetMinutes, form.WindDownMinutes, form.GetUpMinutes, form.MorningBufferMinutes, null, null, null));
	#endregion
}
