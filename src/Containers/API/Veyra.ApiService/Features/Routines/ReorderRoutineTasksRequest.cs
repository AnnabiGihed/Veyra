namespace Veyra.ApiService.Features.Routines;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the new order of the routine.
/// </summary>
/// <param name="Ids">Every active task in the new order.</param>
public sealed record ReorderRoutineTasksRequest(
	[Required] IReadOnlyList<Guid> Ids);
