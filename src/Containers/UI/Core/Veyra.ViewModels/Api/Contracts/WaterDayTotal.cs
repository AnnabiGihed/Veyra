namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The water of one day of a week.
/// </summary>
/// <param name="Date">The day of the total.</param>
/// <param name="TotalMl">What was drunk.</param>
public sealed record WaterDayTotal(
	DateOnly Date,
	int TotalMl);
