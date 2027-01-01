namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the editable sleep profile. A new one proposes only planning margins; the person's own facts, such
///              as work hours and the length of the commute, start empty.
/// </summary>
public sealed class SleepForm
{
	#region Constants
	/// <summary>
	/// The margin proposed for arrival, getting up and the morning, in minutes.
	/// </summary>
	private const int DefaultBufferMinutes = 10;

	/// <summary>
	/// Eight hours of sleep, proposed before a profile exists.
	/// </summary>
	private const int DefaultSleepMinutes = 480;

	/// <summary>
	/// The minutes to fall asleep proposed before a profile exists.
	/// </summary>
	private const int DefaultOnsetMinutes = 15;

	/// <summary>
	/// The wind-down proposed before a profile exists, in minutes.
	/// </summary>
	private const int DefaultWindDownMinutes = 30;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the seven weekdays, Monday first.
	/// </summary>
	public IReadOnlyList<WorkDayForm> Days { get; private set; } = [];

	/// <summary>
	/// Gets or sets how the person commutes.
	/// </summary>
	public CommuteMode CommuteMode { get; set; } = CommuteMode.PublicTransport;

	/// <summary>
	/// Gets or sets the minutes of one commute to work.
	/// </summary>
	public int? CommuteMinutes { get; set; }

	/// <summary>
	/// Gets or sets the minutes to arrive early.
	/// </summary>
	public int ArrivalBufferMinutes { get; set; } = DefaultBufferMinutes;

	/// <summary>
	/// Gets or sets the minutes kept for a variable commute.
	/// </summary>
	public int VariabilityBufferMinutes { get; set; } = DefaultBufferMinutes;

	/// <summary>
	/// Gets or sets the minutes of sleep the person wants each night.
	/// </summary>
	public int SleepNeedMinutes { get; set; } = DefaultSleepMinutes;

	/// <summary>
	/// Gets or sets the minutes to fall asleep.
	/// </summary>
	public int SleepOnsetMinutes { get; set; } = DefaultOnsetMinutes;

	/// <summary>
	/// Gets or sets the quiet minutes before going to bed.
	/// </summary>
	public int WindDownMinutes { get; set; } = DefaultWindDownMinutes;

	/// <summary>
	/// Gets or sets the minutes between waking and leaving the bed.
	/// </summary>
	public int GetUpMinutes { get; set; } = DefaultBufferMinutes;

	/// <summary>
	/// Gets or sets the spare minutes of the morning.
	/// </summary>
	public int MorningBufferMinutes { get; set; } = DefaultBufferMinutes;

	/// <summary>
	/// Gets or sets the wake time of free days.
	/// </summary>
	public TimeOnly? FreeDayWake { get; set; }

	/// <summary>
	/// Gets or sets the earliest acceptable wake time.
	/// </summary>
	public TimeOnly? EarliestWake { get; set; }

	/// <summary>
	/// Gets or sets the latest acceptable bedtime.
	/// </summary>
	public TimeOnly? LatestBedtime { get; set; }

	/// <summary>
	/// Gets the version the changes are based on.
	/// </summary>
	public int Version { get; private set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from the saved profile, or with defaults.
	/// </summary>
	/// <param name="profile">The saved profile, or null.</param>
	/// <returns>A form filled with the profile, or with usual values when there is none.</returns>
	public static SleepForm From(SleepProfileView? profile)
	{
		var form = new SleepForm
		{
			Days = Enumerable.Range(1, 7).Select(offset => Weekday((DayOfWeek)(offset % 7), profile)).ToList(),
		};
		if (profile is null)
		{
			return form;
		}

		var saved = profile.Settings;
		form.Version = profile.Version;
		form.CommuteMode = saved.CommuteMode;
		form.CommuteMinutes = saved.CommuteMinutes;
		form.ArrivalBufferMinutes = saved.ArrivalBufferMinutes;
		form.VariabilityBufferMinutes = saved.VariabilityBufferMinutes;
		form.SleepNeedMinutes = saved.SleepNeedMinutes;
		form.SleepOnsetMinutes = saved.SleepOnsetMinutes;
		form.WindDownMinutes = saved.WindDownMinutes;
		form.GetUpMinutes = saved.GetUpMinutes;
		form.MorningBufferMinutes = saved.MorningBufferMinutes;
		form.FreeDayWake = saved.FreeDayWake;
		form.EarliestWake = saved.EarliestWake;
		form.LatestBedtime = saved.LatestBedtime;
		return form;
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether the commute and the hours of every work day were filled in.
	/// </summary>
	/// <returns><see langword="true"/> when nothing the person has to tell is missing.</returns>
	public bool IsComplete() =>
		CommuteMinutes is not null && Days.All(day => day.Location == WorkLocation.None || (day.Start is not null && day.End is not null));

	/// <summary>
	/// Creates the request that saves the form.
	/// </summary>
	/// <returns>The whole profile as the server stores it.</returns>
	/// <exception cref="InvalidOperationException">The form is not complete.</exception>
	public SaveSleepProfileRequest ToRequest() => new(
		Version,
		Days.Select(day => new WorkDayRequest(
			day.Day,
			day.Location,
			day.Location == WorkLocation.None ? null : day.Start,
			day.Location == WorkLocation.None ? null : day.End)).ToList(),
		CommuteMode,
		CommuteMinutes ?? throw new InvalidOperationException("The commute was not filled in."),
		ArrivalBufferMinutes,
		VariabilityBufferMinutes,
		SleepNeedMinutes,
		SleepOnsetMinutes,
		WindDownMinutes,
		GetUpMinutes,
		MorningBufferMinutes,
		FreeDayWake,
		EarliestWake,
		LatestBedtime);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the form of one weekday.
	/// </summary>
	/// <param name="day">The day of the week.</param>
	/// <param name="profile">The saved profile, or <see langword="null"/>.</param>
	/// <returns>The work day as saved, or a day without work when the profile has none.</returns>
	private static WorkDayForm Weekday(DayOfWeek day, SleepProfileView? profile)
	{
		var saved = profile?.Settings.Days.FirstOrDefault(item => item.Day == day);
		if (profile is not null)
		{
			return new WorkDayForm { Day = day, Location = saved?.Location ?? WorkLocation.None, Start = saved?.Start, End = saved?.End };
		}

		var isWeekend = day is DayOfWeek.Saturday or DayOfWeek.Sunday;
		return isWeekend
			? new WorkDayForm { Day = day }
			: new WorkDayForm { Day = day, Location = WorkLocation.OnSite };
	}
	#endregion
}
