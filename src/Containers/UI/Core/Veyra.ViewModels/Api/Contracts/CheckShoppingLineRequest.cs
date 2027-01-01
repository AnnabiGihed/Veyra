namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a check-off, safe to submit again.
/// </summary>
/// <param name="IsChecked">Whether the item is in the basket.</param>
/// <param name="ActualPriceEur">The amount paid.</param>
/// <param name="OperationId">The identifier the caller made for this write.</param>
/// <param name="RecordedAtUtc">When the caller recorded it.</param>
/// <param name="Quantity">
/// The amount to buy the person saw when they checked the line, in the line's unit; required when checking.
/// </param>
/// <param name="Packs">The packs they saw, or <see langword="null"/> when the line had no product.</param>
/// <param name="IngredientId">
/// The ingredient of the line they saw; required when checking a line that has one, so that a line that was given another
/// ingredient meanwhile is not booked.
/// </param>
/// <param name="ProductId">The product of the line they saw, or <see langword="null"/> without one.</param>
public sealed record CheckShoppingLineRequest(
	bool IsChecked,
	decimal? ActualPriceEur,
	Guid OperationId,
	DateTimeOffset RecordedAtUtc,
	decimal? Quantity,
	int? Packs,
	Guid? IngredientId,
	Guid? ProductId);
