namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Places a legal holiday in a year.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="Holiday">The holiday.</param>
public sealed record PublicHoliday(DateOnly Date, BelgianHoliday Holiday);
