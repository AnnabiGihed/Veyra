namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one logged night.
/// </summary>
/// <param name="Id">The identifier of the sleep log.</param>
/// <param name="Date">The wake date.</param>
/// <param name="BedAtUtc">Going to bed.</param>
/// <param name="WokeAtUtc">Waking.</param>
/// <param name="Source">Whether it was typed in or imported from a device.</param>
/// <param name="SourceId">The identifier at the source.</param>
/// <param name="Quality">The rating.</param>
/// <param name="DurationMinutes">The length in minutes.</param>
public sealed record SleepLogView(
	Guid Id,
	DateOnly Date,
	DateTimeOffset BedAtUtc,
	DateTimeOffset WokeAtUtc,
	SleepSource Source,
	string? SourceId,
	int? Quality,
	int DurationMinutes);
