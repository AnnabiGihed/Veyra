namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the price of one line in one store.
/// </summary>
/// <param name="LineId">The shopping line that is priced.</param>
/// <param name="ProductId">The product chosen.</param>
/// <param name="Packs">The number of packs, rounded up.</param>
/// <param name="CostEur">The cost of the packs.</param>
/// <param name="Freshness">The age grade of the price.</param>
/// <param name="KnownAtUtc">When the price was last seen or confirmed.</param>
/// <param name="HasPromotion">Whether a reduced price was counted.</param>
public sealed record QuotedLine(
	Guid LineId,
	Guid ProductId,
	int Packs,
	decimal CostEur,
	FreshnessLevel Freshness,
	DateTimeOffset KnownAtUtc,
	bool HasPromotion);
