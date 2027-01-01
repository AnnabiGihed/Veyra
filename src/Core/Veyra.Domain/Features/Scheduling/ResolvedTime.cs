namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the instant of a local time and whether a clock change affected it.
/// </summary>
/// <param name="AtUtc">The instant.</param>
/// <param name="ClockChange">The effect of a clock change.</param>
public sealed record ResolvedTime(DateTimeOffset AtUtc, ClockChange ClockChange);
