namespace Veyra.Application.Features.Activity.StartPause;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Pauses activity.
/// </summary>
/// <param name="Period">The reason and days.</param>
/// <param name="OperationId">The identifier the client gave this action.</param>
/// <param name="RecordedAtUtc">When the client recorded the action.</param>
public sealed record StartPauseCommand(
	PausePeriod Period,
	Guid OperationId,
	DateTimeOffset RecordedAtUtc) : ICommand<PauseView>;
