namespace Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the facts of a night before it is recorded.
/// </summary>
/// <param name="Date">The local date on which the person woke.</param>
/// <param name="BedAtUtc">The instant of going to bed.</param>
/// <param name="WokeAtUtc">The instant of waking.</param>
/// <param name="Source">Where the record comes from.</param>
/// <param name="SourceId">The identifier at the source; only for imports.</param>
/// <param name="Quality">The rating from 1 to 5, or <see langword="null"/>.</param>
public sealed record SleepEntry(DateOnly Date, DateTimeOffset BedAtUtc, DateTimeOffset WokeAtUtc, SleepSource Source, string? SourceId, int? Quality);
