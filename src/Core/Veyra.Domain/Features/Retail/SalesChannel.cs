namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how a price is offered. Prices are compared only within one channel.
/// </summary>
public enum SalesChannel
{
	/// <summary>
	/// In the shop.
	/// </summary>
	Shelf = 0,

	/// <summary>
	/// Ordered and collected.
	/// </summary>
	Pickup = 1,

	/// <summary>
	/// Delivered.
	/// </summary>
	Delivery = 2,
}
