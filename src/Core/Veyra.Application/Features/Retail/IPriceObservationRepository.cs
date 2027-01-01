namespace Veyra.Application.Features.Retail;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores price observations.
/// </summary>
public interface IPriceObservationRepository
{
	#region Methods
	/// <summary>
	/// Finds an observation.
	/// </summary>
	/// <param name="id">The observation.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The observation, or nothing.</returns>
	Task<PriceObservation?> FindAsync(PriceObservationId id, CancellationToken cancellationToken);

	/// <summary>
	/// Gives the keys of a source that are stored already.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="keys">The keys asked about.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The known keys.</returns>
	Task<IReadOnlySet<string>> ListKnownKeysAsync(string source, IReadOnlyList<string> keys, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the accepted observations of products, without tracking them.
	/// </summary>
	/// <param name="productIds">The products.</param>
	/// <param name="since">The oldest observation or confirmation wanted.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The observations.</returns>
	Task<IReadOnlyList<PriceObservation>> ListAcceptedAsync(IReadOnlyList<ProductId> productIds, DateTimeOffset since, CancellationToken cancellationToken);

	/// <summary>
	/// Reads only the latest accepted observation of each product, place and channel.
	/// </summary>
	/// <param name="productIds">The products.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The observations.</returns>
	Task<IReadOnlyList<PriceObservation>> ListLatestAcceptedAsync(IReadOnlyList<ProductId> productIds, CancellationToken cancellationToken);

	/// <summary>
	/// Reads the observations of a barcode that are held back only because no product carried it.
	/// </summary>
	/// <param name="barcode">The barcode.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The observations, tracked so that a new verdict is saved.</returns>
	Task<IReadOnlyList<PriceObservation>> ListUnknownBarcodeAsync(string barcode, CancellationToken cancellationToken);

	/// <summary>
	/// Lists one page of observations, the newest import first.
	/// </summary>
	/// <param name="status">The status wanted, or every status.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The page.</returns>
	Task<PageResult<PriceObservation>> ListAsync(ObservationStatus? status, int page, int pageSize, CancellationToken cancellationToken);

	/// <summary>
	/// Adds observations.
	/// </summary>
	/// <param name="observation">The observation.</param>
	void Add(PriceObservation observation);

	/// <summary>
	/// Stops tracking observations, so a long import does not grow without end.
	/// </summary>
	/// <param name="observations">The observations.</param>
	void Release(IReadOnlyList<PriceObservation> observations);
	#endregion
}
