namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Compares the alarm of one proposed day with the confirmed plan.
/// </summary>
/// <param name="Date">The day that differs.</param>
/// <param name="Kind">How it differs.</param>
/// <param name="Minutes">The minutes the alarm moves, negative when earlier; zero otherwise.</param>
public sealed record DayDifference(
	DateOnly Date,
	DayDifferenceKind Kind,
	int Minutes);
