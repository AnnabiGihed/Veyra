namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the shopping trip on Today.
/// </summary>
/// <param name="ListId">The open list.</param>
/// <param name="OpenLines">The lines still to buy.</param>
/// <param name="Trip">The next shopping trip, or <see langword="null"/>.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayShopping(
	Guid? ListId,
	int OpenLines,
	TripSlot? Trip,
	string? EmptyReason);
