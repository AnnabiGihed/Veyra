namespace Veyra.ApiService.Features.Scheduling;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a replayable check-off.
/// </summary>
public sealed record CompletionRequest
{
	#region Properties
	/// <summary>
	/// Gets the identifier the phone chose.
	/// </summary>
	[Required]
	public required Guid OperationId { get; init; }

	/// <summary>
	/// Gets when the person acted.
	/// </summary>
	[Required]
	public required DateTimeOffset RecordedAtUtc { get; init; }

	/// <summary>
	/// Gets a value indicating whether the task was done.
	/// </summary>
	[Required]
	public required bool IsCompleted { get; init; }
	#endregion
}
