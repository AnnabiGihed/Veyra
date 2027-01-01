namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Places a legal holiday in a year.
/// </summary>
/// <param name="Date">The day of the holiday.</param>
/// <param name="Holiday">Which holiday it is.</param>
public sealed record PublicHoliday(
	DateOnly Date,
	BelgianHoliday Holiday);
