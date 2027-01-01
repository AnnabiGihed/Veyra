namespace Veyra.Application.Features.Today;

using Veyra.Application.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the doses on Today.
/// </summary>
/// <param name="Doses">The doses of the date.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodaySupplements(IReadOnlyList<PlannedDoseView> Doses, string? EmptyReason);
