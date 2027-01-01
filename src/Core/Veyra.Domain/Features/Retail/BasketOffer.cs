namespace Veyra.Domain.Features.Retail;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes one price a store is known to ask for one pack.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="IngredientId">The ingredient the product supplies.</param>
/// <param name="PackQuantity">The content of one pack.</param>
/// <param name="PackUnit">The unit of the content.</param>
/// <param name="Channel">The sales channel.</param>
/// <param name="PriceEur">The price of one pack.</param>
/// <param name="ObservedAtUtc">When the price was seen.</param>
/// <param name="ConfirmedAtUtc">When the price was confirmed.</param>
/// <param name="Promotion">The reduced price, when there is one.</param>
public sealed record BasketOffer(
	Guid ProductId,
	Guid IngredientId,
	decimal PackQuantity,
	QuantityUnit PackUnit,
	SalesChannel Channel,
	decimal PriceEur,
	DateTimeOffset ObservedAtUtc,
	DateTimeOffset? ConfirmedAtUtc,
	Promotion? Promotion);
