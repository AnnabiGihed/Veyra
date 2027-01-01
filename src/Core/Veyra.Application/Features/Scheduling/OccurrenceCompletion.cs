namespace Veyra.Application.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says which task occurrence was done. Its type name is part of stored operation receipts.
/// </summary>
/// <param name="StableId">The occurrence.</param>
/// <param name="IsCompleted">Whether it was done.</param>
public sealed record OccurrenceCompletion(
	Guid StableId,
	bool IsCompleted);
