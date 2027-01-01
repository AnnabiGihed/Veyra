namespace Veyra.Application.Features.FoodTracking.Week;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the totals of one day.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Kcal">Energy eaten.</param>
/// <param name="ProteinGrams">Protein eaten.</param>
/// <param name="EntryCount">How many entries; zero means nothing was logged.</param>
public sealed record FoodDayTotalView(DateOnly Date, decimal Kcal, decimal ProteinGrams, int EntryCount);
