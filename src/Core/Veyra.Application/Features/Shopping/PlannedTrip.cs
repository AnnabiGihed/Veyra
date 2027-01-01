namespace Veyra.Application.Features.Shopping;

using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the open list with the trip that is planned for it.
/// </summary>
/// <param name="List">The open list.</param>
/// <param name="Choices">The shopping choices.</param>
/// <param name="Trip">The planned moment, or null when no store is open.</param>
public sealed record PlannedTrip(ShoppingList List, ShoppingPreferenceDetails Choices, TripSlot? Trip);
