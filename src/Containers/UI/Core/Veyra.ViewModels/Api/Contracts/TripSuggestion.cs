namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Suggests when to shop, with at most one follow-up for what stays open.
/// </summary>
/// <param name="Trip">The suggested trip, or <see langword="null"/> when none is needed.</param>
/// <param name="Reasons">Why.</param>
/// <param name="FollowUp">A second trip for what would spoil, or <see langword="null"/>.</param>
public sealed record TripSuggestion(
	TripSlot? Trip,
	IReadOnlyList<TripReason> Reasons,
	TripSlot? FollowUp);
