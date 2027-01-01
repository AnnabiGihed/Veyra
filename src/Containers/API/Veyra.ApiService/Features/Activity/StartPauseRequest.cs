namespace Veyra.ApiService.Features.Activity;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a pause.
/// </summary>
public sealed record StartPauseRequest
{
	#region Properties
	/// <summary>
	/// Gets the reason.
	/// </summary>
	[Required]
	public required PauseReason Reason { get; init; }

	/// <summary>
	/// Gets the first day.
	/// </summary>
	[Required]
	public required DateOnly From { get; init; }

	/// <summary>
	/// Gets the last day.
	/// </summary>
	public DateOnly? To { get; init; }

	/// <summary>
	/// Gets the identifier the client gave this action.
	/// </summary>
	[Required]
	public required Guid OperationId { get; init; }

	/// <summary>
	/// Gets when the client recorded the action.
	/// </summary>
	[Required]
	public required DateTimeOffset RecordedAtUtc { get; init; }
	#endregion
}
