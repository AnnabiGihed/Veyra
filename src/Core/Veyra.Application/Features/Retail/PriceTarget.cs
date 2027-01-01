namespace Veyra.Application.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Identifies what a price belongs to: a product, a place and a channel.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="StoreId">The store of a store price.</param>
/// <param name="ChainId">The chain of a zone price.</param>
/// <param name="PriceZone">The zone of a zone price.</param>
/// <param name="Channel">The channel.</param>
public sealed record PriceTarget(ProductId ProductId, StoreId? StoreId, ChainId? ChainId, string? PriceZone, SalesChannel Channel)
{
	#region Factory Methods
	/// <summary>
	/// Names the target of an observation of a known product.
	/// </summary>
	/// <param name="observation">The observation.</param>
	/// <returns>The target.</returns>
	/// <exception cref="InvalidOperationException">The observation has no product.</exception>
	public static PriceTarget Of(PriceObservation observation)
	{
		ArgumentNullException.ThrowIfNull(observation);
		return Of(observation, observation.ProductId ?? throw new InvalidOperationException("A price target needs a known product."));
	}

	/// <summary>
	/// Names the target an observation has once it belongs to a product.
	/// </summary>
	/// <param name="observation">The observation.</param>
	/// <param name="product">The product.</param>
	/// <returns>The target.</returns>
	public static PriceTarget Of(PriceObservation observation, ProductId product)
	{
		ArgumentNullException.ThrowIfNull(observation);
		return new(product, observation.StoreId, observation.ChainId, observation.PriceZone, observation.Channel);
	}
	#endregion
}
