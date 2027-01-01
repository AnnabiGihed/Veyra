namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries an answer to a check-in.
/// </summary>
/// <param name="Topic">The subject the question was about, such as sleep or energy.</param>
/// <param name="Outcome">The answer.</param>
/// <param name="PlannedOn">The planned date.</param>
/// <param name="Notes">The preparation notes.</param>
public sealed record AnswerCheckInRequest(
	CheckInTopic Topic,
	CheckInOutcome Outcome,
	DateOnly? PlannedOn,
	IReadOnlyList<string>? Notes);
