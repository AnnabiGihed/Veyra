namespace Veyra.Application.Features.Health.AnswerCheckIn;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores an answer to a check-in.
/// </summary>
/// <param name="Topic">The topic.</param>
/// <param name="Outcome">The answer.</param>
/// <param name="PlannedOn">The planned date.</param>
/// <param name="Notes">Preparation notes.</param>
public sealed record AnswerCheckInCommand(
	CheckInTopic Topic,
	CheckInOutcome Outcome,
	DateOnly? PlannedOn,
	IReadOnlyList<string> Notes) : ICommand<CheckInView>;
