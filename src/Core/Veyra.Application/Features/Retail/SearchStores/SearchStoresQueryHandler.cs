namespace Veyra.Application.Features.Retail.SearchStores;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SearchStoresQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="stores">The stores.</param>
public sealed class SearchStoresQueryHandler(IAccountContext context, IFeatureGate featureGate, IStoreRepository stores)
	: IQueryHandler<SearchStoresQuery, StoreSearchView>
{
	#region Constants
	/// <summary>
	/// The radius searched when none is given.
	/// </summary>
	private const double DefaultRadiusKm = 10;

	/// <summary>
	/// The smallest radius a search accepts, in kilometres.
	/// </summary>
	private const double MinimumRadiusKm = 1;

	/// <summary>
	/// The largest radius a search accepts, in kilometres.
	/// </summary>
	private const double MaximumRadiusKm = 50;

	/// <summary>
	/// The approximate length of a degree of latitude, in kilometres, used to size the box that is read.
	/// </summary>
	private const double KilometresPerDegree = 111;

	/// <summary>
	/// The floor of the cosine of the latitude, so that the width of the box is never divided by zero near a pole.
	/// </summary>
	private const double SmallestCosine = 0.01;

	/// <summary>
	/// The most stores one answer lists; it says when there are more.
	/// </summary>
	private const int MaximumStores = 100;

	/// <summary>
	/// The shortest text searched, so that a search does not simply list every store.
	/// </summary>
	private const int MinimumSearchLength = 2;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<StoreSearchView>> Handle(SearchStoresQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Shopping, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<StoreSearchView>();
		}

		return request switch
		{
			{ Search: { } text, Latitude: null, Longitude: null, RadiusKm: null } => await MatchingAsync(text.Trim(), cancellationToken).ConfigureAwait(false),
			{ Search: null, Latitude: { } latitude, Longitude: { } longitude } =>
				await NearAsync(latitude, longitude, request.RadiusKm ?? DefaultRadiusKm, cancellationToken).ConfigureAwait(false),
			_ => Refused(),
		};
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the refusal of a search that cannot be made.
	/// </summary>
	/// <returns>The failure <c>Retail.Store.SearchInvalid</c>.</returns>
	private static Result<StoreSearchView> Refused() => Result.Failure<StoreSearchView>(RetailErrors.SearchInvalid);

	/// <summary>
	/// Checks the position and the radius.
	/// </summary>
	/// <param name="latitude">The latitude.</param>
	/// <param name="longitude">The longitude.</param>
	/// <param name="radiusKm">The radius.</param>
	/// <returns><see langword="true"/> when they are usable.</returns>
	private static bool IsSearchable(double latitude, double longitude, double radiusKm) =>
		Math.Abs(latitude) <= StoreDetails.MaximumLatitude
		&& Math.Abs(longitude) <= StoreDetails.MaximumLongitude
		&& radiusKm is >= MinimumRadiusKm and <= MaximumRadiusKm;

	/// <summary>
	/// Finds the first stores by name whose name or address holds every word of a text.
	/// </summary>
	/// <param name="text">The text, without surrounding spaces.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stores, or <c>Retail.Store.SearchInvalid</c> for a text too short, too long or with control characters.</returns>
	private async Task<Result<StoreSearchView>> MatchingAsync(string text, CancellationToken cancellationToken)
	{
		// The database refuses a zero character, and no name or address holds a control character.
		if (text.Length is < MinimumSearchLength or > StoreDetails.MaximumAddressLength || text.Any(char.IsControl))
		{
			return Refused();
		}

		var page = await stores.ListAsync(1, MaximumStores, text, cancellationToken).ConfigureAwait(false);
		return new StoreSearchView([.. page.Items.Select(store => StoreView.From(store))], page.Total > page.Items.Count);
	}

	/// <summary>
	/// Finds the nearest stores within a radius.
	/// </summary>
	/// <param name="latitude">The latitude.</param>
	/// <param name="longitude">The longitude.</param>
	/// <param name="radiusKm">The radius.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stores, or <c>Retail.Store.SearchInvalid</c> for a position or radius out of range.</returns>
	private async Task<Result<StoreSearchView>> NearAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken)
	{
		if (!IsSearchable(latitude, longitude, radiusKm))
		{
			return Refused();
		}

		// A box around the circle narrows the read; the exact distance is measured afterwards.
		var height = radiusKm / KilometresPerDegree;
		var width = height / Math.Max(SmallestCosine, Math.Cos(latitude * Math.PI / 180));
		var boxed = await stores.ListWithinAsync(latitude - height, latitude + height, longitude - width, longitude + width, cancellationToken).ConfigureAwait(false);
		List<StoreView> near =
		[
			.. boxed.Select(store => StoreView.From(store, GeoDistance.Kilometres(latitude, longitude, store.Latitude, store.Longitude)))
				.Where(view => view.DistanceKm <= radiusKm)
				.OrderBy(view => view.DistanceKm)
				.ThenBy(view => view.Id),
		];
		return new StoreSearchView([.. near.Take(MaximumStores)], near.Count > MaximumStores);
	}
	#endregion
}
