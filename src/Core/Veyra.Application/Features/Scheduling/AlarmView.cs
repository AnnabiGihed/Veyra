namespace Veyra.Application.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one alarm to register.
/// </summary>
/// <param name="StableId">The identifier to register.</param>
/// <param name="Date">The plan date.</param>
/// <param name="WakeLocal">The local wake time.</param>
/// <param name="ZoneId">The zone.</param>
/// <param name="RingAtUtc">The instant to ring.</param>
/// <param name="ClockChange">The effect of a clock change.</param>
public sealed record AlarmView(
	Guid StableId,
	DateOnly Date,
	TimeOnly WakeLocal,
	string ZoneId,
	DateTimeOffset RingAtUtc,
	ClockChange ClockChange)
{
	#region Factory Methods
	/// <summary>
	/// Describes an alarm.
	/// </summary>
	/// <param name="alarm">The record to describe.</param>
	/// <returns>The view.</returns>
	public static AlarmView From(AlarmInstance alarm) => new(alarm.StableId, alarm.Date, alarm.WakeLocal, alarm.ZoneId, alarm.RingAtUtc, alarm.ClockChange);
	#endregion
}
