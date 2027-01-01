namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the editable sleep profile. The usual work hours are entered once and count for every work day that
///              has no hours of its own. A new profile proposes only planning margins; the person's own facts, such as
///              work hours and the length of the commute, start empty.
/// </summary>
public sealed class SleepForm
{
	#region Constants
	/// <summary>
	/// The shortest sleep the server accepts, in minutes.
	/// </summary>
	public const int MinimumSleepMinutes = 300;

	/// <summary>
	/// The longest sleep the server accepts, in minutes.
	/// </summary>
	public const int MaximumSleepMinutes = 660;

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
	/// Gets or sets where the person usually works.
	/// </summary>
	public WorkLocation UsualLocation { get; set; } = WorkLocation.OnSite;

	/// <summary>
	/// Gets or sets when work usually starts.
	/// </summary>
	public TimeOnly? UsualStart { get; set; }

	/// <summary>
	/// Gets or sets when work usually ends.
	/// </summary>
	public TimeOnly? UsualEnd { get; set; }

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
	/// Gets or sets the minutes of sleep the person wants each night, or null while the typed length cannot be used.
	/// </summary>
	public int? SleepNeedMinutes { get; set; } = DefaultSleepMinutes;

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
	/// <param name="earlier">The form this one replaces, or null. Its usual hours stay the usual ones while a saved day has them.</param>
	/// <returns>A form filled with the profile, or with usual values when there is none.</returns>
	public static SleepForm From(SleepProfileView? profile, SleepForm? earlier = null)
	{
		if (profile is null)
		{
			return new SleepForm { Days = Week().Select(day => new WorkDayForm { Day = day, IsWorked = IsUsualWorkDay(day) }).ToList() };
		}

		var form = new SleepForm();
		var saved = profile.Settings;
		form.Version = profile.Version;
		form.FillWorkWeek(saved.Days, earlier);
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
	/// Tells whether the sleep, the commute and the hours of every work day were filled in.
	/// </summary>
	/// <returns><see langword="true"/> when nothing the person has to tell is missing.</returns>
	public bool IsComplete() =>
		SleepNeedMinutes is not null && CommuteMinutes is not null && Days.Select(HoursOf).All(hours => hours.Location == WorkLocation.None || hours is { Start: not null, End: not null });

	/// <summary>
	/// Gets the hours that count for a weekday.
	/// </summary>
	/// <param name="day">A day of this form.</param>
	/// <returns>The day's own hours, the usual hours, or <see cref="WorkLocation.None"/> without times when it is not worked.</returns>
	public WorkHours HoursOf(WorkDayForm day)
	{
		ArgumentNullException.ThrowIfNull(day);
		if (!day.IsWorked)
		{
			return new WorkHours(day.Day, WorkLocation.None, null, null);
		}

		return day.HasOwnHours
			? new WorkHours(day.Day, day.Location, day.Start, day.End)
			: new WorkHours(day.Day, UsualLocation, UsualStart, UsualEnd);
	}

	/// <summary>
	/// Chooses the days that are worked; a day that is added follows the usual hours.
	/// </summary>
	/// <param name="days">Every worked day.</param>
	public void SetWorkedDays(IEnumerable<DayOfWeek> days)
	{
		ArgumentNullException.ThrowIfNull(days);
		var worked = days.ToHashSet();
		foreach (var day in Days)
		{
			if (!worked.Contains(day.Day))
			{
				day.UseUsualHours();
			}

			day.IsWorked = worked.Contains(day.Day);
		}
	}

	/// <summary>
	/// Creates the request that saves the form.
	/// </summary>
	/// <returns>The whole profile as the server stores it.</returns>
	/// <exception cref="InvalidOperationException">The form is not complete.</exception>
	public SaveSleepProfileRequest ToRequest() => new(
		Version,
		Days.Select(HoursOf).Select(hours => new WorkDayRequest(hours.Day, hours.Location, hours.Start, hours.End)).ToList(),
		CommuteMode,
		CommuteMinutes ?? throw new InvalidOperationException("The commute was not filled in."),
		ArrivalBufferMinutes,
		VariabilityBufferMinutes,
		SleepNeedMinutes ?? throw new InvalidOperationException("The sleep was not filled in."),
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
	/// Lists the weekdays from Monday.
	/// </summary>
	/// <returns>The seven weekdays.</returns>
	private static IEnumerable<DayOfWeek> Week() => Enum.GetValues<DayOfWeek>().OrderBy(day => day == DayOfWeek.Sunday);

	/// <summary>
	/// Tells whether a new profile proposes to work on a day.
	/// </summary>
	/// <param name="day">The weekday.</param>
	/// <returns><see langword="true"/> from Monday to Friday.</returns>
	private static bool IsUsualWorkDay(DayOfWeek day) => day is not (DayOfWeek.Saturday or DayOfWeek.Sunday);

	/// <summary>
	/// Reads the saved week back as usual hours and exceptions. The server stores only the hours of each day, so the hours the
	/// person entered as usual are kept where known, and otherwise the hours most days share are the usual ones. Hours with a
	/// location this version does not know stay an exception, so that they never spread to another day.
	/// </summary>
	/// <param name="saved">The saved weekdays; a missing one is not worked.</param>
	/// <param name="earlier">The form with the usual hours the person entered, or null.</param>
	private void FillWorkWeek(IReadOnlyList<WorkHours> saved, SleepForm? earlier)
	{
		var worked = saved.Where(hours => hours.Location != WorkLocation.None).ToDictionary(hours => hours.Day);
		var usual = Week().Where(worked.ContainsKey).Select(day => worked[day])
			.Where(hours => Enum.IsDefined(hours.Location))
			.GroupBy(hours => (hours.Location, hours.Start, hours.End))
			.OrderByDescending(group => earlier is not null && group.Key == (earlier.UsualLocation, earlier.UsualStart, earlier.UsualEnd))
			.ThenByDescending(group => group.Count())
			.FirstOrDefault();
		if (usual is not null)
		{
			(UsualLocation, UsualStart, UsualEnd) = usual.Key;
		}

		var days = Week().Select(day => new WorkDayForm { Day = day, IsWorked = worked.ContainsKey(day) }).ToList();
		foreach (var day in days.Where(day => day.IsWorked && HoursOf(day) != worked[day.Day]))
		{
			day.UseOwnHours(worked[day.Day]);
		}

		Days = days;
	}
	#endregion
}
