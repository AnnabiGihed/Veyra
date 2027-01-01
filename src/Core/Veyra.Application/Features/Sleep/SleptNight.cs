namespace Veyra.Application.Features.Sleep;

using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the values of a night to record, which also identify a repeated submission.
/// </summary>
/// <param name="BedAtUtc">Going to bed.</param>
/// <param name="WokeAtUtc">Waking.</param>
/// <param name="Source">Where the night comes from.</param>
/// <param name="SourceId">The identifier at the source; only for imports.</param>
/// <param name="Quality">The rating from 1 to 5.</param>
public sealed record SleptNight(DateTimeOffset BedAtUtc, DateTimeOffset WokeAtUtc, SleepSource Source, string? SourceId, int? Quality);
