namespace Veyra.ApiService.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a check-off, safe to submit again.
/// </summary>
public sealed record CheckShoppingLineRequest
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether the item is in the basket.
	/// </summary>
	public required bool IsChecked { get; init; }

	/// <summary>
	/// Gets the amount paid.
	/// </summary>
	public decimal? ActualPriceEur { get; init; }

	/// <summary>
	/// Gets the amount to buy the person saw when they checked the line, in its unit; required when checking. It is
	/// recorded as bought, whatever the line asks by the time the check arrives.
	/// </summary>
	public decimal? Quantity { get; init; }

	/// <summary>
	/// Gets the number of packs they saw, when the line suggested a product.
	/// </summary>
	public int? Packs { get; init; }

	/// <summary>
	/// Gets the ingredient of the line as the person saw it; required when checking a line that has one. A check for a
	/// line that holds another ingredient by now is refused with <c>Shopping.Line.Changed</c>.
	/// </summary>
	public Guid? IngredientId { get; init; }

	/// <summary>
	/// Gets the product of the line as the person saw it, or nothing without one. When the line has another product by
	/// now, the quantity seen is recorded without product and packs.
	/// </summary>
	public Guid? ProductId { get; init; }

	/// <summary>
	/// Gets the identifier the caller made for this write.
	/// </summary>
	public required Guid OperationId { get; init; }

	/// <summary>
	/// Gets when the caller recorded it.
	/// </summary>
	public required DateTimeOffset RecordedAtUtc { get; init; }
	#endregion
}
