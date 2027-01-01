namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Offers one way out of a conflict.
/// </summary>
/// <param name="Conflict">The conflict it answers.</param>
/// <param name="Kind">The way out.</param>
/// <param name="TaskId">The task to move, or null.</param>
/// <param name="Minutes">The minutes gained; for PlanSuggestionKind.KeepAsIs the minutes of sleep at stake.</param>
public sealed record PlanSuggestion(
	PlanConflict Conflict,
	PlanSuggestionKind Kind,
	Guid? TaskId,
	int Minutes);
