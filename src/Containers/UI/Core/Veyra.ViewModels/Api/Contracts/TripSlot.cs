namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives a day and time to shop.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Time">The local time.</param>
public sealed record TripSlot(
	DateOnly Date,
	TimeOnly Time);
