namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a replayable check-off.
/// </summary>
/// <param name="OperationId">The identifier the phone chose.</param>
/// <param name="RecordedAtUtc">When the person acted.</param>
/// <param name="IsCompleted">Whether the task was done.</param>
public sealed record CompletionRequest(
	Guid OperationId,
	DateTimeOffset RecordedAtUtc,
	bool IsCompleted);
