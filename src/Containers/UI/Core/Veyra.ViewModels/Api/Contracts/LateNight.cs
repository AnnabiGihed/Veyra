namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the sleep lost by going to bed at a given moment while the alarm stays as it is.
/// </summary>
/// <param name="Date">The date of the next alarm.</param>
/// <param name="WakeAtUtc">The unchanged alarm.</param>
/// <param name="LightsOutAtUtc">The planned lights-out.</param>
/// <param name="LostSleepMinutes">The minutes of sleep lost against the plan.</param>
/// <param name="RemainingSleepMinutes">The planned sleep that is still possible.</param>
public sealed record LateNight(
	DateOnly Date,
	DateTimeOffset WakeAtUtc,
	DateTimeOffset? LightsOutAtUtc,
	int LostSleepMinutes,
	int RemainingSleepMinutes);
