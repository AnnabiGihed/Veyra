namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the suggestion the person accepts, as it was read.
/// </summary>
/// <param name="MissedOn">The day that was missed.</param>
/// <param name="SuggestedOn">The suggested day.</param>
public sealed record AcceptRescheduleRequest(
	DateOnly MissedOn,
	DateOnly SuggestedOn);
