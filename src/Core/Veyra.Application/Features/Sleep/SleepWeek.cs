namespace Veyra.Application.Features.Sleep;

using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Compares a week with the week before.
/// </summary>
/// <param name="Week">The requested week.</param>
/// <param name="PreviousWeek">The week before.</param>
public sealed record SleepWeek(
	SleepWeekSummary Week,
	SleepWeekSummary PreviousWeek);
