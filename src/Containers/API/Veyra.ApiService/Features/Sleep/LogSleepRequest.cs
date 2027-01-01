namespace Veyra.ApiService.Features.Sleep;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a night to record.
/// </summary>
public sealed record LogSleepRequest
{
	#region Properties
	/// <summary>
	/// Gets when the person went to bed.
	/// </summary>
	[Required]
	public required DateTimeOffset BedAtUtc { get; init; }

	/// <summary>
	/// Gets when the person woke.
	/// </summary>
	[Required]
	public required DateTimeOffset WokeAtUtc { get; init; }

	/// <summary>
	/// Gets the source.
	/// </summary>
	[Required]
	public required SleepSource Source { get; init; }

	/// <summary>
	/// Gets the identifier at the source; only for imports.
	/// </summary>
	public string? SourceId { get; init; }

	/// <summary>
	/// Gets the rating from 1 to 5.
	/// </summary>
	public int? Quality { get; init; }

	/// <summary>
	/// Gets the identifier the caller made for this write, which makes a repeated submission harmless.
	/// </summary>
	public required Guid OperationId { get; init; }

	/// <summary>
	/// Gets when the caller recorded the night.
	/// </summary>
	public required DateTimeOffset RecordedAtUtc { get; init; }
	#endregion
}
