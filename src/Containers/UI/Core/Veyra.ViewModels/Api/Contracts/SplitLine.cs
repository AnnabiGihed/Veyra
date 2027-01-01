namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says where to buy one line when the basket is split.
/// </summary>
/// <param name="LineId">The shopping line bought in that store.</param>
/// <param name="StoreId">The cheapest store for it.</param>
/// <param name="CostEur">The cost there.</param>
public sealed record SplitLine(
	Guid LineId,
	Guid StoreId,
	decimal CostEur);
