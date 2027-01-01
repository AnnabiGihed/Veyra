namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the sleep profile to save.
/// </summary>
/// <param name="ExpectedVersion">The version that was read; zero for the first save.</param>
/// <param name="Days">The seven weekdays.</param>
/// <param name="CommuteMode">How the person travels.</param>
/// <param name="CommuteMinutes">The one-way commute.</param>
/// <param name="ArrivalBufferMinutes">The margin before work.</param>
/// <param name="VariabilityBufferMinutes">The margin for a slow commute.</param>
/// <param name="SleepNeedMinutes">The wanted sleep.</param>
/// <param name="SleepOnsetMinutes">The time to fall asleep.</param>
/// <param name="WindDownMinutes">The quiet time before lights-out.</param>
/// <param name="GetUpMinutes">The time to leave the bed.</param>
/// <param name="MorningBufferMinutes">The spare morning time.</param>
/// <param name="FreeDayWake">The wake time on free days.</param>
/// <param name="EarliestWake">The alarm never rings before this time.</param>
/// <param name="LatestBedtime">The latest lights-out.</param>
public sealed record SaveSleepProfileRequest(
	int ExpectedVersion,
	IReadOnlyList<WorkDayRequest> Days,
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
