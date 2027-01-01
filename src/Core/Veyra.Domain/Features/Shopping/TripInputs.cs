namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds everything a trip suggestion is derived from.
/// </summary>
/// <param name="Now">The current local time of the person.</param>
/// <param name="PreferredDay">The usual shopping day.</param>
/// <param name="PreferredTime">The usual shopping time.</param>
/// <param name="WorkDays">The working hours of the coming dates that are work days.</param>
/// <param name="StoreHours">The opening hours of each preferred store; empty when unknown.</param>
/// <param name="FirstPerishableUse">The first day food that spoils is needed.</param>
/// <param name="IsIncomplete">Whether something is still to buy.</param>
public sealed record TripInputs(
	DateTime Now,
	DayOfWeek PreferredDay,
	TimeOnly PreferredTime,
	IReadOnlyDictionary<DateOnly, TimeSpanOfWork> WorkDays,
	IReadOnlyList<IReadOnlyList<Retail.OpeningHours>> StoreHours,
	DateOnly? FirstPerishableUse,
	bool IsIncomplete);
