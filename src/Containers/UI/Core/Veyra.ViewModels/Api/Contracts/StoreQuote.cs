namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives what one store is known to charge for a basket.
/// </summary>
/// <param name="StoreId">The store the basket is priced in.</param>
/// <param name="SubtotalEur">The cost of the lines with a fresh or recent price.</param>
/// <param name="Lines">Those lines.</param>
/// <param name="EstimatedLines">Lines with only a stale price, which is not counted.</param>
/// <param name="MissingLineIds">Lines without a usable price.</param>
/// <param name="IsComplete">Whether every line has a fresh or recent price, which ranking requires.</param>
public sealed record StoreQuote(
	Guid StoreId,
	decimal SubtotalEur,
	IReadOnlyList<QuotedLine> Lines,
	IReadOnlyList<QuotedLine> EstimatedLines,
	IReadOnlyList<Guid> MissingLineIds,
	bool IsComplete);
