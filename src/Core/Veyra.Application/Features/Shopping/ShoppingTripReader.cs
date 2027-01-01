namespace Veyra.Application.Features.Shopping;

using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Suggests when to shop for a list, from the choices, the stores, the working hours and the food that spoils.
/// </summary>
/// <param name="lists">The lists.</param>
/// <param name="preferences">The shopping choices.</param>
/// <param name="stores">The stores.</param>
/// <param name="demand">The needs of the meals.</param>
/// <param name="catalog">The catalogue.</param>
/// <param name="featureGate">Keeps the meals out while meal planning is off or without consent.</param>
/// <param name="work">The working hours.</param>
/// <param name="calendar">The time of the person.</param>
public sealed class ShoppingTripReader(
	IShoppingListRepository lists,
	IShoppingPreferencesRepository preferences,
	IStoreRepository stores,
	IMealDemandReader demand,
	CatalogReader catalog,
	IFeatureGate featureGate,
	IWorkCalendar work,
	AccountCalendar calendar)
{
	#region Constants
	/// <summary>
	/// Food that keeps no longer than this many days counts as perishable.
	/// </summary>
	private const int PerishableDays = 7;

	/// <summary>
	/// The days whose working hours are read.
	/// </summary>
	private const int LookAheadDays = 21;
	#endregion

	#region Public Methods
	/// <summary>
	/// Plans the trip of the open list.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The list with its trip, or null without an open list.</returns>
	public async Task<PlannedTrip?> FindAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var list = await lists.FindCurrentAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (list is null)
		{
			return null;
		}

		var own = await ChoicesAsync(accountId, cancellationToken).ConfigureAwait(false);
		var suggestion = await SuggestAsync(accountId, list, cancellationToken).ConfigureAwait(false);
		return new PlannedTrip(list, own, suggestion.Trip);
	}

	/// <summary>
	/// Suggests the trip of one list.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="list">The list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The suggestion with its reasons.</returns>
	public async Task<TripSuggestion> SuggestAsync(AccountId accountId, ShoppingList list, CancellationToken cancellationToken)
	{
		var now = await calendar.NowAsync(accountId, cancellationToken).ConfigureAwait(false);
		return await SuggestAsOfAsync(accountId, list, now, cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Suggests the trip of one list as it stood at a local moment.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="list">The list.</param>
	/// <param name="now">The local moment to plan from.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The suggestion with its reasons.</returns>
	public async Task<TripSuggestion> SuggestAsOfAsync(AccountId accountId, ShoppingList list, DateTime now, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(list);
		var own = await ChoicesAsync(accountId, cancellationToken).ConfigureAwait(false);
		var today = DateOnly.FromDateTime(now);
		var preferred = await stores.ListByIdsAsync(own.StoreIds, cancellationToken).ConfigureAwait(false);
		var workDays = await work.ReadAsync(accountId, today, today.AddDays(LookAheadDays), cancellationToken).ConfigureAwait(false);
		var perishable = await FirstPerishableUseAsync(accountId, list, cancellationToken).ConfigureAwait(false);
		return TripPlanner.Plan(new TripInputs(
			now,
			own.ShoppingDay,
			own.ShoppingTime,
			workDays,
			[.. preferred.Select(store => store.Hours)],
			perishable,
			list.IsIncomplete));
	}

	/// <summary>
	/// Reads the choices, or the defaults.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The choices.</returns>
	public async Task<ShoppingPreferenceDetails> ChoicesAsync(AccountId accountId, CancellationToken cancellationToken) =>
		(await preferences.FindAsync(accountId, cancellationToken).ConfigureAwait(false))?.Details ?? ShoppingPreferenceDetails.Default;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the first day food that spoils quickly is cooked, while meal planning is on. A list that is bought or closed
	/// keeps counting all its lines, so that completing it does not move its trip.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="list">The list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The day, or nothing.</returns>
	private async Task<DateOnly?> FirstPerishableUseAsync(AccountId accountId, ShoppingList list, CancellationToken cancellationToken)
	{
		var meals = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (meals.IsFailure)
		{
			return null;
		}

		var isDone = list.Status != ShoppingListStatus.Open || !list.IsIncomplete;
		var needs = await demand.ReadAsync(accountId, list.From, list.To, cancellationToken).ConfigureAwait(false);
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var bought = list.Lines.Where(line => line.ToBuy > 0 && (isDone || !line.IsChecked)).Select(line => line.IngredientId).ToHashSet();
		var uses = needs.Entries
			.Where(entry => bought.Contains(entry.IngredientId) && ingredients.GetValueOrDefault(entry.IngredientId)?.ShelfLifeDays <= PerishableDays)
			.Select(entry => entry.UseOn)
			.ToList();
		return uses.Count > 0 ? uses.Min() : null;
	}
	#endregion
}
