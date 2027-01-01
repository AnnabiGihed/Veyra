namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the cheapest way over several stores that each cover the whole basket.
/// </summary>
/// <param name="TotalEur">The total cost.</param>
/// <param name="SavingEur">The saving against the cheapest single store.</param>
/// <param name="Lines">Where to buy each line.</param>
public sealed record SplitBasket(
	decimal TotalEur,
	decimal SavingEur,
	IReadOnlyList<SplitLine> Lines);
