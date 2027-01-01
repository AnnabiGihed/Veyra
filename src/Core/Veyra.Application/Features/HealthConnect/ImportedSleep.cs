namespace Veyra.Application.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A night read from Health Connect.
/// </summary>
/// <param name="BedAtUtc">Going to bed.</param>
/// <param name="WokeAtUtc">Waking.</param>
/// <param name="SourceId">The identifier at the source.</param>
/// <param name="Quality">The quality, if given.</param>
public sealed record ImportedSleep(
	DateTimeOffset BedAtUtc,
	DateTimeOffset WokeAtUtc,
	string SourceId,
	int? Quality);
