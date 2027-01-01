namespace Veyra.Domain.Features.Sleep;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds everything a person tells the planner about work, commute and sleep. The numeric limits are input
///               sanity limits, not health advice.
/// </summary>
/// <param name="Days">The seven weekdays, each exactly once.</param>
/// <param name="CommuteMode">How the person travels.</param>
/// <param name="CommuteMinutes">The usual one-way commute, 0 to 240 minutes.</param>
/// <param name="ArrivalBufferMinutes">The margin before work starts, 0 to 120 minutes.</param>
/// <param name="VariabilityBufferMinutes">The margin for a slow commute, 0 to 120 minutes.</param>
/// <param name="SleepNeedMinutes">The sleep the person wants, 300 to 660 minutes.</param>
/// <param name="SleepOnsetMinutes">The time to fall asleep, 0 to 120 minutes.</param>
/// <param name="WindDownMinutes">The quiet time before lights-out, 0 to 180 minutes.</param>
/// <param name="GetUpMinutes">The time to leave the bed, 0 to 60 minutes.</param>
/// <param name="MorningBufferMinutes">The spare time in the morning, 0 to 120 minutes.</param>
/// <param name="FreeDayWake">The wake time on days without work, or <see langword="null"/> for no alarm.</param>
/// <param name="EarliestWake">The earliest acceptable wake time, or <see langword="null"/> for none.</param>
/// <param name="LatestBedtime">The latest acceptable lights-out, or <see langword="null"/> for none; noon or later means the evening before.</param>
public sealed record SleepSettings(
	IReadOnlyList<WorkHours> Days,
	CommuteMode CommuteMode,
	int CommuteMinutes,
	int ArrivalBufferMinutes,
	int VariabilityBufferMinutes,
	int SleepNeedMinutes,
	int SleepOnsetMinutes,
	int WindDownMinutes,
	int GetUpMinutes,
	int MorningBufferMinutes,
	TimeOnly? FreeDayWake,
	TimeOnly? EarliestWake,
	TimeOnly? LatestBedtime)
{
	#region Constants
	/// <summary>
	/// The number of weekdays a profile describes.
	/// </summary>
	public const int DaysPerWeek = 7;

	/// <summary>
	/// The longest one-way commute accepted as input.
	/// </summary>
	public const int MaximumCommuteMinutes = 240;

	/// <summary>
	/// The longest arrival, variability or morning buffer accepted as input, also the longest sleep onset.
	/// </summary>
	public const int MaximumBufferMinutes = 120;

	/// <summary>
	/// The shortest sleep need accepted as input.
	/// </summary>
	public const int MinimumSleepNeedMinutes = 300;

	/// <summary>
	/// The longest sleep need accepted as input.
	/// </summary>
	public const int MaximumSleepNeedMinutes = 660;

	/// <summary>
	/// The longest wind-down accepted as input.
	/// </summary>
	public const int MaximumWindDownMinutes = 180;

	/// <summary>
	/// The longest get-up time accepted as input.
	/// </summary>
	public const int MaximumGetUpMinutes = 60;
	#endregion

	#region Public Methods
	/// <summary>
	/// Checks the input sanity limits. They are not health advice.
	/// </summary>
	/// <returns>Success, or a validation failure with a <see cref="SleepProfileErrors"/> code.</returns>
	public Result Validate()
	{
		if (Days is null || Days.Count != DaysPerWeek || Days.Select(day => day.Day).Distinct().Count() != DaysPerWeek)
		{
			return Result.Failure(SleepProfileErrors.DaysInvalid, ResultExceptionType.ValidationError);
		}

		if (!Days.All(day => day.IsValid()))
		{
			return Result.Failure(SleepProfileErrors.WorkHoursInvalid, ResultExceptionType.ValidationError);
		}

		return IsWithinLimits() ? Result.Success() : Result.Failure(SleepProfileErrors.OutOfRange, ResultExceptionType.ValidationError);
	}

	/// <summary>
	/// Finds the usual hours of a weekday.
	/// </summary>
	/// <param name="day">The weekday.</param>
	/// <returns>The hours of that day.</returns>
	/// <exception cref="InvalidOperationException">The settings do not describe the day; <see cref="Validate"/> prevents this.</exception>
	public WorkHours HoursOf(DayOfWeek day) => Days.Single(hours => hours.Day == day);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks a duration against zero and its limit.
	/// </summary>
	/// <param name="value">The duration in minutes.</param>
	/// <param name="maximum">The limit.</param>
	/// <returns><see langword="true"/> when the duration is inside.</returns>
	private static bool IsDuration(int value, int maximum) => value >= 0 && value <= maximum;

	/// <summary>
	/// Checks every numeric limit and the commute mode.
	/// </summary>
	/// <returns><see langword="true"/> when all are inside.</returns>
	private bool IsWithinLimits() =>
		Enum.IsDefined(CommuteMode)
		&& IsDuration(CommuteMinutes, MaximumCommuteMinutes)
		&& IsDuration(ArrivalBufferMinutes, MaximumBufferMinutes)
		&& IsDuration(VariabilityBufferMinutes, MaximumBufferMinutes)
		&& SleepNeedMinutes is >= MinimumSleepNeedMinutes and <= MaximumSleepNeedMinutes
		&& IsDuration(SleepOnsetMinutes, MaximumBufferMinutes)
		&& IsDuration(WindDownMinutes, MaximumWindDownMinutes)
		&& IsDuration(GetUpMinutes, MaximumGetUpMinutes)
		&& IsDuration(MorningBufferMinutes, MaximumBufferMinutes);
	#endregion
}
