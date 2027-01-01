namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one alarm to register.
/// </summary>
/// <param name="StableId">The identifier to register.</param>
/// <param name="Date">The plan date.</param>
/// <param name="WakeLocal">The local wake time.</param>
/// <param name="ZoneId">The time zone the wake time was planned in.</param>
/// <param name="RingAtUtc">The instant to ring.</param>
/// <param name="ClockChange">The effect of a clock change.</param>
public sealed record AlarmView(
	Guid StableId,
	DateOnly Date,
	TimeOnly WakeLocal,
	string ZoneId,
	DateTimeOffset RingAtUtc,
	ClockChange ClockChange);
