namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Edits when and where to shop and the evening summary.
/// </summary>
/// <param name="services">The services every screen uses.</param>
/// <param name="synchronizer">Applies reminder changes to the phone.</param>
/// <param name="location">Says where the phone is when the person asks for shops nearby.</param>
public sealed class ShoppingPreferencesViewModel(ScreenServices services, IDeviceSynchronizer synchronizer, IDeviceLocation location) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// How far around the person shops are looked for, in kilometres.
	/// </summary>
	private const int SearchRadiusKm = 10;

	/// <summary>
	/// The fewest characters the server searches for.
	/// </summary>
	private const int MinimumSearchLength = 2;
	#endregion

	#region Fields
	/// <summary>
	/// The preferences that were read.
	/// </summary>
	private ShoppingPreferencesView? saved;
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the usual day of the trip.
	/// </summary>
	public DayOfWeek ShoppingDay { get; set; } = DayOfWeek.Saturday;

	/// <summary>
	/// Gets or sets the usual time of the trip.
	/// </summary>
	public TimeOnly? ShoppingTime { get; set; }

	/// <summary>
	/// Gets or sets the stores to compare.
	/// </summary>
	public IEnumerable<Guid> StoreIds { get; set; } = [];

	/// <summary>
	/// Gets the chosen shops that are known by name and those found by the last search.
	/// </summary>
	public IReadOnlyList<StoreView> Stores { get; private set; } = [];

	/// <summary>
	/// Gets a value indicating whether the last search found the phone but no shop around it.
	/// </summary>
	public bool IsNoneNearby { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the last search matched more shops than it listed.
	/// </summary>
	public bool HasMoreStores { get; private set; }

	/// <summary>
	/// Gets or sets the name, municipality or postcode to look for.
	/// </summary>
	public string Search { get; set; } = string.Empty;

	/// <summary>
	/// Gets a value indicating whether the last search by text matched no shop.
	/// </summary>
	public bool IsNoneMatching { get; private set; }

	/// <summary>
	/// Gets or sets how the person shops.
	/// </summary>
	public SalesChannel Channel { get; set; } = SalesChannel.Shelf;

	/// <summary>
	/// Gets or sets a value indicating whether an evening summary is wanted.
	/// </summary>
	public bool IsEveningSummaryOn { get; set; }

	/// <summary>
	/// Gets or sets when the evening summary comes.
	/// </summary>
	public TimeOnly EveningSummaryTime { get; set; } = new(19, 0);

	/// <summary>
	/// Gets or sets a value indicating whether a reminder near the store is wanted.
	/// </summary>
	public bool IsLocationReminderOn { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Saves the preferences.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether the server took the preferences.</returns>
	public async Task<bool> SaveAsync(CancellationToken cancellationToken)
	{
		if (ShoppingTime is not { } shoppingTime)
		{
			SayFillIn();
			return false;
		}

		var body = new SaveShoppingPreferencesRequest(
			ShoppingDay: ShoppingDay,
			ShoppingTime: shoppingTime,
			StoreIds: StoreIds.ToList(),
			Channel: Channel,
			IsEveningSummaryOn: IsEveningSummaryOn,
			EveningSummaryTime: EveningSummaryTime,
			IsLocationReminderOn: IsLocationReminderOn,
			ExpectedVersion: saved?.Version ?? 0);
		var request = Endpoints.SaveShoppingPreferences(body);
		if (!await ApplyAsync(request, cancellationToken).ConfigureAwait(false))
		{
			return false;
		}

		var chosen = Stores.Where(store => StoreIds.Contains(store.Id)).ToList();
		if (!IsDemo)
		{
			await Services.Cache.WriteAsync<IReadOnlyList<StoreView>>(Endpoints.ChosenStoresKey, chosen, cancellationToken).ConfigureAwait(false);
		}

		await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
		Say("Shopping.PreferencesSaved", isProblem: false);
		return true;
	}

	/// <summary>
	/// Looks for shops around the phone. The position is used for this one call and not kept.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the shops are shown.</returns>
	public async Task FindNearbyAsync(CancellationToken cancellationToken)
	{
		IsNoneNearby = false;
		HasMoreStores = false;
		var position = await location.GetCoarsePositionAsync(cancellationToken).ConfigureAwait(false);
		if (position is null)
		{
			Say("Shopping.NoLocation", isProblem: true);
			return;
		}

		var result = await ChangeAsync(Endpoints.StoresNear(position.Latitude, position.Longitude, SearchRadiusKm), cancellationToken).ConfigureAwait(false);
		if (result.Value is { } found)
		{
			Show(found.Stores);
			IsNoneMatching = false;
			IsNoneNearby = found.Stores.Count == 0;
			HasMoreStores = found.HasMore;
		}

		Notify();
	}

	/// <summary>
	/// Looks for shops by name, municipality or postcode, without any position.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the shops are shown.</returns>
	public async Task SearchAsync(CancellationToken cancellationToken)
	{
		IsNoneMatching = false;
		HasMoreStores = false;
		var text = Search.Trim();
		if (text.Length < MinimumSearchLength)
		{
			Say("Shopping.SearchTooShort", isProblem: true);
			return;
		}

		var result = await ChangeAsync(Endpoints.StoresMatching(text), cancellationToken).ConfigureAwait(false);
		if (result.Value is { } found)
		{
			Show(found.Stores);
			IsNoneNearby = false;
			IsNoneMatching = found.Stores.Count == 0;
			HasMoreStores = found.HasMore;
		}

		Notify();
	}

	/// <summary>
	/// Removes a shop from the chosen ones; it counts after saving.
	/// </summary>
	/// <param name="id">The shop.</param>
	public void Unchoose(Guid id)
	{
		StoreIds = StoreIds.Where(other => other != id).ToList();
		Notify();
	}

	/// <summary>
	/// Adds a shop to the chosen ones; it counts after saving.
	/// </summary>
	/// <param name="id">The shop.</param>
	public void Choose(Guid id)
	{
		if (!StoreIds.Contains(id))
		{
			StoreIds = [.. StoreIds, id];
			Notify();
		}
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		saved = await ReadAsync(Endpoints.ShoppingPreferences(), cancellationToken).ConfigureAwait(false);
		if (saved is { Details: var details })
		{
			ShoppingDay = details.ShoppingDay;
			ShoppingTime = details.ShoppingTime;
			StoreIds = details.StoreIds;
			Channel = details.Channel;
			IsEveningSummaryOn = details.IsEveningSummaryOn;
			EveningSummaryTime = details.EveningSummaryTime;
			IsLocationReminderOn = details.IsLocationReminderOn;
		}

		Stores = await Services.Cache.ReadAsync<IReadOnlyList<StoreView>>(Endpoints.ChosenStoresKey, cancellationToken).ConfigureAwait(false) ?? [];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Lists the shops of a search. Shops chosen earlier stay listed, so that another search does not drop them.
	/// </summary>
	/// <param name="found">The shops of the search.</param>
	private void Show(IReadOnlyList<StoreView> found) =>
		Stores = found.Concat(Stores.Where(store => StoreIds.Contains(store.Id) && found.All(other => other.Id != store.Id))).ToList();
	#endregion
}
