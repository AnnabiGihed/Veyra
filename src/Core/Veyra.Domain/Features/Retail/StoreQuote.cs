namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives what one store is known to charge for a basket.
/// </summary>
/// <param name="StoreId">The store.</param>
/// <param name="SubtotalEur">The cost of the lines with a fresh or recent price.</param>
/// <param name="Lines">Those lines.</param>
/// <param name="EstimatedLines">Lines with only a stale price, which is not counted.</param>
/// <param name="MissingLineIds">Lines without a usable price.</param>
public sealed record StoreQuote(
	Guid StoreId,
	decimal SubtotalEur,
	IReadOnlyList<QuotedLine> Lines,
	IReadOnlyList<QuotedLine> EstimatedLines,
	IReadOnlyList<Guid> MissingLineIds)
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether every line has a fresh or recent price, which ranking requires.
	/// </summary>
	public bool IsComplete => Lines.Count > 0 && EstimatedLines.Count == 0 && MissingLineIds.Count == 0;
	#endregion
}
