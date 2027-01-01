namespace Veyra.Application.Features.Sleep;

using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one logged night.
/// </summary>
/// <param name="Id">The identifier of the sleep log.</param>
/// <param name="Date">The wake date.</param>
/// <param name="BedAtUtc">Going to bed.</param>
/// <param name="WokeAtUtc">Waking.</param>
/// <param name="Source">The source.</param>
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
	int DurationMinutes)
{
	#region Factory Methods
	/// <summary>
	/// Describes a night.
	/// </summary>
	/// <param name="log">The record to describe.</param>
	/// <returns>The view.</returns>
	public static SleepLogView From(SleepLog log) => new(log.Id.Value, log.Date, log.BedAtUtc, log.WokeAtUtc, log.Source, log.SourceId, log.Quality, log.DurationMinutes);
	#endregion
}
