namespace Veyra.Application.Features.Today;

using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the shopping trip on Today.
/// </summary>
/// <param name="ListId">The open list.</param>
/// <param name="OpenLines">The lines still to buy.</param>
/// <param name="Trip">The planned moment.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayShopping(Guid? ListId, int OpenLines, TripSlot? Trip, string? EmptyReason);
