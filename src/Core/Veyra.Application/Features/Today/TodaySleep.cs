namespace Veyra.Application.Features.Today;

using Veyra.Application.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows sleep planning on Today.
/// </summary>
/// <param name="NextAlarm">The alarm of the date that is still to ring, or null.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodaySleep(AlarmView? NextAlarm, string? EmptyReason);
