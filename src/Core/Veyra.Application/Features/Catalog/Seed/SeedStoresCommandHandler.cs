namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Adds the shipped shops that are not stored yet. A stored shop is never changed, so corrections by staff
///               stay, and a shop staff or an import already added at the same place is not added twice.
/// </summary>
/// <param name="source">Reads the shipped content.</param>
/// <param name="stores">The shops.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SeedStoresCommandHandler(ICatalogSampleSource source, IStoreRepository stores, IUnitOfWork unitOfWork)
	: ICommandHandler<SeedStoresCommand>
{
	#region Constants
	/// <summary>
	/// How close two positions of one chain count as the same shop: about the size of a supermarket and its car park.
	/// </summary>
	private const double SamePlaceKm = 0.06;
	#endregion

	#region Public Methods
	/// <summary>
	/// Adds what is missing.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A success, also when nothing was missing, or why a shop was refused.</returns>
	public async Task<Result> Handle(SeedStoresCommand request, CancellationToken cancellationToken)
	{
		var known = await stores.ListExternalAsync(cancellationToken).ConfigureAwait(false);
		var missing = source.ReadStores().Where(item => !known.ContainsKey(item.ExternalKey)).ToList();
		if (missing.Count == 0)
		{
			return Result.Success();
		}

		var others = (await ListAroundAsync(missing, cancellationToken).ConfigureAwait(false))
			.Where(store => store.ExternalKey?.StartsWith(Store.MapKeyPrefix, StringComparison.Ordinal) != true)
			.ToLookup(store => store.ChainId.Value);
		foreach (var item in missing.Where(item => !others[item.Details.ChainId].Any(store => IsSamePlace(store, item.Details))))
		{
			var created = Store.Create(item.Details, item.ExternalKey);
			if (created.IsFailure)
			{
				return created.ForwardFailure();
			}

			stores.Add(created.Value);
		}

		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether a stored shop stands where a shipped one of its chain does.
	/// </summary>
	/// <param name="store">The stored shop.</param>
	/// <param name="shipped">The shipped shop.</param>
	/// <returns><see langword="true"/> when they are the same shop.</returns>
	private static bool IsSamePlace(Store store, StoreDetails shipped) =>
		GeoDistance.Kilometres(store.Latitude, store.Longitude, shipped.Latitude, shipped.Longitude) <= SamePlaceKm;

	/// <summary>
	/// Reads the stored shops in the area of the missing ones at once, because asking for each would take thousands of reads.
	/// </summary>
	/// <param name="missing">The missing shops; at least one.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stored shops.</returns>
	private Task<IReadOnlyList<Store>> ListAroundAsync(List<SampleStore> missing, CancellationToken cancellationToken)
	{
		// A hundredth of a degree is further than two positions of one shop can lie apart.
		const double Margin = 0.01;
		return stores.ListWithinAsync(
			missing.Min(item => item.Details.Latitude) - Margin,
			missing.Max(item => item.Details.Latitude) + Margin,
			missing.Min(item => item.Details.Longitude) - Margin,
			missing.Max(item => item.Details.Longitude) + Margin,
			cancellationToken);
	}
	#endregion
}
