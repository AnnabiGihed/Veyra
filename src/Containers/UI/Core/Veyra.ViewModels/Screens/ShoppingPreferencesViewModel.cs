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
	/// The fewest characters that start a search; fewer match too many shops to be of use.
	/// </summary>
	private const int MinimumSearchLength = 3;
	#endregion

	#region Static Instances
	/// <summary>
	/// How long the person must stop typing before a search starts, so that not every letter asks the server.
	/// </summary>
	private static readonly TimeSpan TypingPause = TimeSpan.FromMilliseconds(300);
	#endregion

	#region Fields
	/// <summary>
	/// Counts the searches, so that the answer to an older one is not shown over a newer one.
	/// </summary>
	private int lastSearch;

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
	/// Gets a value indicating whether shops are being looked for by text.
	/// </summary>
	public bool IsSearching { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the last search by text got no answer, which does not mean that there is no shop.
	/// </summary>
	public bool HasSearchFailed { get; private set; }

	/// <summary>
	/// Gets a value indicating whether shops nearby are being looked for.
	/// </summary>
	public bool IsLocating { get; private set; }

	/// <summary>
	/// Gets the words for why the last search nearby failed, or null. They are shown by the button, because a message under
	/// the heading is out of sight there.
	/// </summary>
	public string? NearbyProblem { get; private set; }

	/// <summary>
	/// Gets why the phone gave the last search no position, or null. The person can solve it in the phone's settings.
	/// </summary>
	public LocationProblem? PositionProblem { get; private set; }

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
		var search = StartSearch();
		Search = string.Empty;
		IsLocating = true;
		Notify();
		var reading = await location.GetCoarsePositionAsync(cancellationToken).ConfigureAwait(false);

		// When the person started typing meanwhile, those suggestions count and this search is dropped.
		if (search == lastSearch)
		{
			await ShowNearbyAsync(reading, search, cancellationToken).ConfigureAwait(false);
		}

		IsLocating = false;
		Notify();
	}

	/// <summary>
	/// Opens the phone's settings where the position can be allowed or switched on.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the settings were asked to open.</returns>
	public Task OpenLocationSettingsAsync(CancellationToken cancellationToken) =>
		PositionProblem is { } problem ? location.OpenSettingsAsync(problem, cancellationToken) : Task.CompletedTask;

	/// <summary>
	/// Suggests shops by name, municipality or postcode while the person types, without any position. A problem is shown by
	/// the field and never as a failed action, because the person did not ask for one.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the shops are shown or a newer search took over.</returns>
	public async Task SuggestAsync(CancellationToken cancellationToken)
	{
		var search = StartSearch();
		var text = Search.Trim();
		if (text.Length < MinimumSearchLength)
		{
			Show([]);
			Notify();
			return;
		}

		IsSearching = true;
		Notify();
		try
		{
			await Task.Delay(TypingPause, Services.Clock, cancellationToken).ConfigureAwait(false);
			if (search != lastSearch)
			{
				return;
			}

			var result = await Services.Api.SendAsync(Endpoints.StoresMatching(text), cancellationToken).ConfigureAwait(false);
			if (search == lastSearch)
			{
				ShowMatches(result.Value);
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			// The screen closed, so nobody waits for the suggestions.
		}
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
	/// Forgets what the search before found out and makes its late answer count no more.
	/// </summary>
	/// <returns>The number of the new search.</returns>
	private int StartSearch()
	{
		IsNoneNearby = false;
		NearbyProblem = null;
		PositionProblem = null;
		IsNoneMatching = false;
		HasMoreStores = false;
		HasSearchFailed = false;
		IsSearching = false;
		return ++lastSearch;
	}

	/// <summary>
	/// Shows the shops around a position, or why there are none to show.
	/// </summary>
	/// <param name="reading">What the phone told.</param>
	/// <param name="search">The number of the search, which a newer one makes void.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the answer is kept for the screen.</returns>
	private async Task ShowNearbyAsync(LocationReading reading, int search, CancellationToken cancellationToken)
	{
		if (reading.Position is not { } position)
		{
			PositionProblem = reading.Problem;
			NearbyProblem = Localizer[$"Shopping.Location{reading.Problem}"];
			return;
		}

		var result = await Services.Api.SendAsync(Endpoints.StoresNear(position.Latitude, position.Longitude, SearchRadiusKm), cancellationToken).ConfigureAwait(false);
		if (search != lastSearch)
		{
			return;
		}

		if (result.Error is { } error)
		{
			NearbyProblem = Describe(error);
			return;
		}

		Show(result.Value?.Stores ?? []);
		IsNoneNearby = result.Value?.Stores.Count == 0;
		HasMoreStores = result.Value?.HasMore == true;
	}

	/// <summary>
	/// Shows the answer to a search by text.
	/// </summary>
	/// <param name="found">The answer, or <see langword="null"/> when the server gave none.</param>
	private void ShowMatches(StoreSearchView? found)
	{
		IsSearching = false;
		HasSearchFailed = found is null;
		IsNoneMatching = found?.Stores.Count == 0;
		HasMoreStores = found?.HasMore == true;
		Show(found?.Stores ?? []);
		Notify();
	}

	/// <summary>
	/// Lists the shops of a search. Shops chosen earlier stay listed, so that another search does not drop them.
	/// </summary>
	/// <param name="found">The shops of the search.</param>
	private void Show(IReadOnlyList<StoreView> found) =>
		Stores = found.Concat(Stores.Where(store => StoreIds.Contains(store.Id) && found.All(other => other.Id != store.Id))).ToList();
	#endregion
}
