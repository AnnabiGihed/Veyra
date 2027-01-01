namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the new order of the routine.
/// </summary>
/// <param name="Ids">Every active task in the new order.</param>
public sealed record ReorderRoutineTasksRequest(
	IReadOnlyList<Guid> Ids);
