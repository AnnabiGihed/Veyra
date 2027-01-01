namespace Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how much sleep a plan reserved for one wake date.
/// </summary>
/// <param name="Date">The wake date.</param>
/// <param name="SleepMinutes">The planned sleep in minutes.</param>
public sealed record PlannedNight(DateOnly Date, int SleepMinutes);
