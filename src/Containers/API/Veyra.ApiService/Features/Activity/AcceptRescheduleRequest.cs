namespace Veyra.ApiService.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the suggestion the person accepts, as it was read.
/// </summary>
public sealed record AcceptRescheduleRequest
{
	#region Properties
	/// <summary>
	/// Gets the day that was missed.
	/// </summary>
	public required DateOnly MissedOn { get; init; }

	/// <summary>
	/// Gets the suggested day.
	/// </summary>
	public required DateOnly SuggestedOn { get; init; }
	#endregion
}
