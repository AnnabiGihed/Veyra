namespace Veyra.Application.Features.Activity.LogSession;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Logs a done activity.
/// </summary>
/// <param name="Activity">What was done.</param>
/// <param name="OperationId">The identifier the client gave this action.</param>
/// <param name="RecordedAtUtc">When the client recorded the action.</param>
public sealed record LogSessionCommand(
	DoneActivity Activity,
	Guid OperationId,
	DateTimeOffset RecordedAtUtc) : ICommand<SessionView>;
