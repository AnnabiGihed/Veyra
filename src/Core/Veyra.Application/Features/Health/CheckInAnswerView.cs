namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One stored answer.
/// </summary>
/// <param name="Topic">The topic.</param>
/// <param name="Outcome">The answer.</param>
/// <param name="PlannedOn">The planned date.</param>
/// <param name="Notes">The preparation notes.</param>
/// <param name="AnsweredOn">The date of the answer.</param>
public sealed record CheckInAnswerView(
	CheckInTopic Topic,
	CheckInOutcome Outcome,
	DateOnly? PlannedOn,
	IReadOnlyList<string> Notes,
	DateOnly AnsweredOn);
