namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a pause.
/// </summary>
/// <param name="Reason">Why activity is put on hold.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="OperationId">The identifier the client gave this action.</param>
/// <param name="RecordedAtUtc">When the client recorded the action.</param>
public sealed record StartPauseRequest(
	PauseReason Reason,
	DateOnly From,
	DateOnly? To,
	Guid OperationId,
	DateTimeOffset RecordedAtUtc);
