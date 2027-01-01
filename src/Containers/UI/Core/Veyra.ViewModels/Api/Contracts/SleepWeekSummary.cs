namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Compares the planned and the logged sleep of one week.
/// </summary>
/// <param name="Monday">The first day of the week.</param>
/// <param name="NightsLogged">The number of wake dates with a log.</param>
/// <param name="AverageActualMinutes">The average logged sleep, or null without logs.</param>
/// <param name="AveragePlannedMinutes">The average planned sleep, or null without a plan.</param>
public sealed record SleepWeekSummary(
	DateOnly Monday,
	int NightsLogged,
	int? AverageActualMinutes,
	int? AveragePlannedMinutes);
