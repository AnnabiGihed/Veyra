namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what differs on one date.
/// </summary>
/// <param name="Kind">What differs.</param>
/// <param name="StartTime">The local start of work; required for an early or late start.</param>
/// <param name="ExtraCommuteMinutes">The extra commute of a disruption, 1 to 240 minutes.</param>
public sealed record DayChange(DayOverrideKind Kind, TimeOnly? StartTime, int ExtraCommuteMinutes);
