namespace Veyra.Application.Features.Scheduling.CompleteOccurrence;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Application.Features.Operations;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks a routine task off or back on; a phone may send it again (ADR-0017).
/// </summary>
/// <param name="Completion">What was done.</param>
/// <param name="OperationId">The identifier the phone chose.</param>
/// <param name="RecordedAtUtc">When the person acted.</param>
public sealed record CompleteOccurrenceCommand(OccurrenceCompletion Completion, Guid OperationId, DateTimeOffset RecordedAtUtc) : ICommand;
