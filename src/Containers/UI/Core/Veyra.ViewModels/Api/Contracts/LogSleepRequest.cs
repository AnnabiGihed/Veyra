namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a night to record.
/// </summary>
/// <param name="BedAtUtc">When the person went to bed.</param>
/// <param name="WokeAtUtc">When the person woke.</param>
/// <param name="Source">Whether it was typed in or imported from a device.</param>
/// <param name="SourceId">The identifier at the source; only for imports.</param>
/// <param name="Quality">The rating from 1 to 5.</param>
/// <param name="OperationId">The identifier the caller made for this write, which makes a repeated submission harmless.</param>
/// <param name="RecordedAtUtc">When the caller recorded the night.</param>
public sealed record LogSleepRequest(
	DateTimeOffset BedAtUtc,
	DateTimeOffset WokeAtUtc,
	SleepSource Source,
	string? SourceId,
	int? Quality,
	Guid OperationId,
	DateTimeOffset RecordedAtUtc);
