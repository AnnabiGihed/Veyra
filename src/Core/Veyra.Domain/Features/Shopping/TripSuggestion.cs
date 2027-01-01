namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Suggests when to shop, with at most one follow-up for what stays open.
/// </summary>
/// <param name="Trip">The day and time, or nothing when no store opens in the coming week.</param>
/// <param name="Reasons">Why.</param>
/// <param name="FollowUp">The one later chance.</param>
public sealed record TripSuggestion(TripSlot? Trip, IReadOnlyList<TripReason> Reasons, TripSlot? FollowUp);
