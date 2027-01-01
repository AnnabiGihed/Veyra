namespace Veyra.ViewModels.Api.Contracts;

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
/// <param name="FreeDayWake">The wake time on days without work, or null for no alarm.</param>
/// <param name="EarliestWake">The earliest acceptable wake time, or null for none.</param>
/// <param name="LatestBedtime">The latest acceptable lights-out, or null for none; noon or later means the evening before.</param>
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
	TimeOnly? LatestBedtime);
