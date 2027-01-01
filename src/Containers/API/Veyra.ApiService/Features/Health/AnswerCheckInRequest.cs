namespace Veyra.ApiService.Features.Health;

using Veyra.ApiService.Features.Shared;
using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries an answer to a check-in.
/// </summary>
public sealed record AnswerCheckInRequest
{
	#region Properties
	/// <summary>
	/// Gets the topic.
	/// </summary>
	[Required]
	public required CheckInTopic Topic { get; init; }

	/// <summary>
	/// Gets the answer.
	/// </summary>
	[Required]
	public required CheckInOutcome Outcome { get; init; }

	/// <summary>
	/// Gets the planned date.
	/// </summary>
	public DateOnly? PlannedOn { get; init; }

	/// <summary>
	/// Gets the preparation notes.
	/// </summary>
	[NoNullEntries]
	public IReadOnlyList<string>? Notes { get; init; }
	#endregion
}
