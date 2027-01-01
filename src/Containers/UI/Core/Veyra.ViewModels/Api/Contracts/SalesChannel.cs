namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how a price is offered. Prices are compared only within one channel.
/// </summary>
public enum SalesChannel
{
	/// <summary>
	/// Bought in the shop at shelf prices.
	/// </summary>
	Shelf = 0,

	/// <summary>
	/// Ordered online and collected.
	/// </summary>
	Pickup = 1,

	/// <summary>
	/// Ordered online and delivered.
	/// </summary>
	Delivery = 2,
}
