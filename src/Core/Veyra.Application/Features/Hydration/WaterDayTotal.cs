namespace Veyra.Application.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The water of one day of a week.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="TotalMl">What was drunk.</param>
public sealed record WaterDayTotal(
	DateOnly Date,
	int TotalMl);
