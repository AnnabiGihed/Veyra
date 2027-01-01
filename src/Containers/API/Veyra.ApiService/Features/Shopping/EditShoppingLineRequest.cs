namespace Veyra.ApiService.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the new amount or product of a line; at least one of both is needed.
/// </summary>
public sealed record EditShoppingLineRequest
{
	#region Properties
	/// <summary>
	/// Gets the new amount to buy, in the unit of the line.
	/// </summary>
	public decimal? Quantity { get; init; }

	/// <summary>
	/// Gets the product to buy.
	/// </summary>
	public Guid? ProductId { get; init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	public required int ExpectedVersion { get; init; }
	#endregion
}
