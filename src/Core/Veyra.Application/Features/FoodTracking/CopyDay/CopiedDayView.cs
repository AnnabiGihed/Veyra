namespace Veyra.Application.Features.FoodTracking.CopyDay;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Answers a copied day.
/// </summary>
/// <param name="Entries">Everything now logged on the target day.</param>
/// <param name="SkippedCount">The meals left out because their time had not come yet.</param>
public sealed record CopiedDayView(IReadOnlyList<FoodEntryView> Entries, int SkippedCount);
