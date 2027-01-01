namespace Veyra.ApiService.Features.Sleep;

using Veyra.ApiService.Features.Shared;
using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the sleep profile to save.
/// </summary>
public sealed record SaveSleepProfileRequest
{
	#region Properties
	/// <summary>
	/// Gets the version that was read; zero for the first save.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }

	/// <summary>
	/// Gets the seven weekdays.
	/// </summary>
	[Required]
	[NoNullEntries]
	public required IReadOnlyList<WorkDayRequest> Days { get; init; }

	/// <summary>
	/// Gets how the person travels.
	/// </summary>
	[Required]
	public required CommuteMode CommuteMode { get; init; }

	/// <summary>
	/// Gets the one-way commute.
	/// </summary>
	[Required]
	public required int CommuteMinutes { get; init; }

	/// <summary>
	/// Gets the margin before work.
	/// </summary>
	[Required]
	public required int ArrivalBufferMinutes { get; init; }

	/// <summary>
	/// Gets the margin for a slow commute.
	/// </summary>
	[Required]
	public required int VariabilityBufferMinutes { get; init; }

	/// <summary>
	/// Gets the wanted sleep.
	/// </summary>
	[Required]
	public required int SleepNeedMinutes { get; init; }

	/// <summary>
	/// Gets the time to fall asleep.
	/// </summary>
	[Required]
	public required int SleepOnsetMinutes { get; init; }

	/// <summary>
	/// Gets the quiet time before lights-out.
	/// </summary>
	[Required]
	public required int WindDownMinutes { get; init; }

	/// <summary>
	/// Gets the time to leave the bed.
	/// </summary>
	[Required]
	public required int GetUpMinutes { get; init; }

	/// <summary>
	/// Gets the spare morning time.
	/// </summary>
	[Required]
	public required int MorningBufferMinutes { get; init; }

	/// <summary>
	/// Gets the wake time on free days.
	/// </summary>
	public TimeOnly? FreeDayWake { get; init; }

	/// <summary>
	/// Gets the earliest wake.
	/// </summary>
	public TimeOnly? EarliestWake { get; init; }

	/// <summary>
	/// Gets the latest lights-out.
	/// </summary>
	public TimeOnly? LatestBedtime { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the settings.
	/// </summary>
	/// <returns>The value; call it only after model validation, which guarantees the required values.</returns>
	public SleepSettings ToSettings() => new(
		[.. Days.OfType<WorkDayRequest>().Select(day => day.ToHours())],
		CommuteMode,
		CommuteMinutes,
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
}
