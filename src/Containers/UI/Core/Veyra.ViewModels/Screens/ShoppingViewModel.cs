namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the shopping screen: the list, check-off, basket comparison and the end of a trip.
/// </summary>
/// <param name="services">The shared services.</param>
public sealed class ShoppingViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The days a new list covers after today.
	/// </summary>
	private const int ListDays = 6;

	/// <summary>
	/// The server's code for a check of a line that was given another ingredient.
	/// </summary>
	private const string LineChangedCode = "Shopping.Line.Changed";
	#endregion

	#region Fields
	/// <summary>
	/// The shopping changes made on the phone that the server has not accepted yet.
	/// </summary>
	private IReadOnlyList<OfflineAction> pending = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the line whose amount is being changed, or <see langword="null"/>.
	/// </summary>
	public ShoppingLineView? Edited { get; private set; }

	/// <summary>
	/// Gets or sets the new amount to buy of <see cref="Edited"/>, in its unit.
	/// </summary>
	public decimal? EditedQuantity { get; set; }

	/// <summary>
	/// Gets the open list, or null.
	/// </summary>
	public ShoppingListView? List { get; private set; }

	/// <summary>
	/// Gets when the server suggests to go.
	/// </summary>
	public TripSuggestion? Trip { get; private set; }

	/// <summary>
	/// Gets the meals proposed after a skipped trip.
	/// </summary>
	public IReadOnlyList<FallbackMealView> Fallbacks { get; private set; } = [];

	/// <summary>
	/// Gets or sets the name of a line to add.
	/// </summary>
	public string NewName { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the quantity of a line to add.
	/// </summary>
	public decimal? NewQuantity { get; set; } = 1;

	/// <summary>
	/// Gets or sets the unit of a line to add.
	/// </summary>
	public QuantityUnit NewUnit { get; set; } = QuantityUnit.Piece;

	/// <summary>
	/// Gets or sets the aisle of a line to add.
	/// </summary>
	public Aisle NewAisle { get; set; } = Aisle.Other;

	/// <summary>
	/// Gets the basket comparison, or null.
	/// </summary>
	public BasketComparison? Comparison { get; private set; }

	/// <summary>
	/// Gets the known shops, to name the compared ones.
	/// </summary>
	public IReadOnlyList<StoreView> Stores { get; private set; } = [];

	/// <summary>
	/// Gets or sets the way of buying that is compared.
	/// </summary>
	public SalesChannel Channel { get; set; } = SalesChannel.Shelf;

	/// <summary>
	/// Gets or sets the amount paid for the whole trip.
	/// </summary>
	public decimal? ActualTotalEur { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether bought items go to the pantry.
	/// </summary>
	public bool AddsToPantry { get; set; } = true;
	#endregion

	#region Public Methods
	/// <summary>
	/// Fills in a common product. The person can change every value before adding it.
	/// </summary>
	/// <param name="grocery">The product.</param>
	public void Fill(CommonGrocery grocery)
	{
		var preset = GroceryPreset.Of(grocery);
		NewName = Localizer.Name(grocery);
		NewQuantity = preset.Quantity;
		NewUnit = preset.Unit;
		NewAisle = preset.Aisle;
		Notify();
	}

	/// <summary>
	/// Adds a line of the person's own to the list.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public async Task AddLineAsync(CancellationToken cancellationToken)
	{
		if (List is null)
		{
			return;
		}

		if (string.IsNullOrWhiteSpace(NewName))
		{
			Say("Common.NameMissing", isProblem: true);
			return;
		}

		if (NewQuantity is not > 0)
		{
			Say("Food.QuantityMissing", isProblem: true);
			return;
		}

		var body = new AddShoppingLineRequest(null, NewName.Trim(), NewQuantity.Value, NewUnit, NewAisle);
		if (await ApplyAsync(Endpoints.AddListLine(List.Id, body), cancellationToken).ConfigureAwait(false))
		{
			NewName = string.Empty;
			Notify();
		}
	}

	/// <summary>
	/// Removes a line from the list.
	/// </summary>
	/// <param name="line">The line to take off the list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public Task RemoveLineAsync(ShoppingLineView line, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(line);
		return List is null ? Task.CompletedTask : ApplyOrReloadAsync(Endpoints.DeleteListLine(List.Id, line.StableId), cancellationToken);
	}

	/// <summary>
	/// Records what was paid for a line, which also checks it off.
	/// </summary>
	/// <param name="line">The line that was bought.</param>
	/// <param name="price">The price in euros, or null to leave it unknown.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	public Task<bool> SetPriceAsync(ShoppingLineView line, decimal? price, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(line);
		var listId = List?.Id ?? Guid.Empty;
		return RecordCheckAsync(
			line.Name,
			(id, at) => Endpoints.CheckListLine(listId, line.StableId, new CheckShoppingLineRequest(true, price, id, at, line.ToBuy, line.Packs, line.IngredientId, line.ProductId)),
			cancellationToken);
	}

	/// <summary>
	/// Rebuilds the list from the meals and the stock.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public Task RegenerateAsync(CancellationToken cancellationToken) =>
		List is null
			? Task.CompletedTask
			: ApplyOrReloadAsync(Endpoints.RegenerateList(List.Id, new ShoppingVersionRequest(List.Version)), cancellationToken);

	/// <summary>
	/// Puts the proposed fallback meal in the place of a meal that cannot be cooked after a skipped trip.
	/// </summary>
	/// <param name="fallback">The proposal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task UseFallbackAsync(FallbackMealView fallback, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(fallback);
		if (fallback.ProposedRecipeId is not { } recipe)
		{
			return;
		}

		var monday = fallback.Date.AddDays(-(((int)fallback.Date.DayOfWeek + 6) % 7));
		var plan = (await ChangeAsync(Endpoints.MealPlan(monday), cancellationToken).ConfigureAwait(false)).Value;
		var slot = plan?.Slots.FirstOrDefault(candidate => candidate.Date == fallback.Date && candidate.Kind == fallback.Kind);
		if (plan is null || slot is null)
		{
			Say("Shopping.FallbackGone", isProblem: true);
			return;
		}

		var body = new SwapMealRequest(recipe, plan.Revision);
		if ((await ChangeAsync(Endpoints.SwapMeal(monday, slot.StableId, body), cancellationToken).ConfigureAwait(false)).Value is not null)
		{
			Fallbacks = Fallbacks.Where(other => other != fallback).ToList();
			Say("Shopping.FallbackUsed", isProblem: false);
		}
	}

	/// <summary>
	/// Tells whether an item is checked, counting what waits for the server.
	/// </summary>
	/// <param name="line">The item.</param>
	/// <returns>Whether it is in the basket.</returns>
	public bool IsChecked(ShoppingLineView line)
	{
		ArgumentNullException.ThrowIfNull(line);
		return PendingFor(line)?.Body.GetProperty("isChecked").GetBoolean() ?? line.IsChecked;
	}

	/// <summary>
	/// Tells whether an item's check-off waits for the server.
	/// </summary>
	/// <param name="line">The item.</param>
	/// <returns>Whether it waits.</returns>
	public bool IsPending(ShoppingLineView line) => PendingFor(line) is not null;

	/// <summary>
	/// Checks an item off or on, online or not.
	/// </summary>
	/// <param name="line">The item.</param>
	/// <param name="isChecked">The wanted state.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	public Task<bool> CheckAsync(ShoppingLineView line, bool isChecked, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(line);
		var listId = List?.Id ?? Guid.Empty;

		// Captured at the tap: a queued tick must not take whatever the line says when it is sent.
		decimal? quantity = isChecked ? line.ToBuy : null;
		var packs = isChecked ? line.Packs : null;
		var ingredientId = isChecked ? line.IngredientId : null;
		var productId = isChecked ? line.ProductId : null;
		return RecordCheckAsync(
			line.Name,
			(id, at) => Endpoints.CheckListLine(listId, line.StableId, new CheckShoppingLineRequest(isChecked, null, id, at, quantity, packs, ingredientId, productId)),
			cancellationToken);
	}

	/// <summary>
	/// Creates a list for the coming week.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is shown.</returns>
	public async Task CreateAsync(CancellationToken cancellationToken)
	{
		var today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		var request = new CreateShoppingListRequest(today, today.AddDays(ListDays));
		await ApplyAsync(Endpoints.CreateList(request), cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Compares the basket across shops.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the comparison is shown.</returns>
	public async Task CompareAsync(CancellationToken cancellationToken)
	{
		if (List is null)
		{
			return;
		}

		Stores = await Services.Cache.ReadAsync<IReadOnlyList<StoreView>>(Endpoints.ChosenStoresKey, cancellationToken).ConfigureAwait(false) ?? [];
		Comparison = (await ChangeAsync(Endpoints.CompareList(List.Id, Channel), cancellationToken).ConfigureAwait(false)).Value;
		Notify();
	}

	/// <summary>
	/// Names a shop of the comparison.
	/// </summary>
	/// <param name="storeId">The shop.</param>
	/// <returns>The name, or a text saying the shop has no name yet when it was never searched on this phone.</returns>
	public string StoreName(Guid storeId) => Stores.FirstOrDefault(store => store.Id == storeId)?.Details.Name ?? Localizer["Shopping.UnnamedStore"];

	/// <summary>
	/// Records that the trip is done.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task CompleteAsync(CancellationToken cancellationToken) =>
		List is null
			? Task.CompletedTask
			: ApplyOrReloadAsync(Endpoints.CompleteTrip(List.Id, new CompleteShoppingTripRequest(List.Version, ActualTotalEur, AddsToPantry)), cancellationToken);

	/// <summary>
	/// Records that the trip did not happen and shows the meals the server proposes instead.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the proposals are shown.</returns>
	public async Task SkipAsync(CancellationToken cancellationToken)
	{
		if (List is null)
		{
			return;
		}

		var request = Endpoints.SkipTrip(List.Id, new ShoppingVersionRequest(List.Version));
		var result = await ChangeAsync(request, cancellationToken).ConfigureAwait(false);
		if (result.Value is { } skipped)
		{
			await LoadAsync(cancellationToken).ConfigureAwait(false);
			Fallbacks = skipped.FallbackMeals;
			Notify();
		}
	}

	/// <summary>
	/// Starts changing the amount of a line.
	/// </summary>
	/// <param name="line">The line.</param>
	public void Edit(ShoppingLineView line)
	{
		ArgumentNullException.ThrowIfNull(line);
		Edited = line;
		EditedQuantity = line.ToBuy;
		Notify();
	}

	/// <summary>
	/// Leaves the line as it is.
	/// </summary>
	public void CancelEdit()
	{
		Edited = null;
		Notify();
	}

	/// <summary>
	/// Saves the new amount of the edited line.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the server answered.</returns>
	public async Task SaveLineAsync(CancellationToken cancellationToken)
	{
		if (List is null || Edited is not { } line)
		{
			return;
		}

		if (EditedQuantity is not > 0)
		{
			Say("Food.QuantityMissing", isProblem: true);
			return;
		}

		var request = Endpoints.EditListLine(List.Id, line.StableId, new EditShoppingLineRequest(EditedQuantity.Value, null, List.Version));
		if (await ApplyOrReloadAsync(request, cancellationToken).ConfigureAwait(false))
		{
			Edited = null;
			Notify();
		}
	}

	/// <summary>
	/// Buys one of the offered substitutes instead.
	/// </summary>
	/// <param name="line">The line.</param>
	/// <param name="ingredientId">The substitute.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the server answered.</returns>
	public Task ReplaceAsync(ShoppingLineView line, Guid ingredientId, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(line);
		return List is null
			? Task.CompletedTask
			: ApplyOrReloadAsync(Endpoints.ReplaceListLine(List.Id, line.StableId, new ReplaceShoppingLineRequest(ingredientId, List.Version)), cancellationToken);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => List is not null;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		Comparison = null;
		List = await ReadAsync(Endpoints.CurrentList(), cancellationToken).ConfigureAwait(false);
		pending = await PendingAsync(OfflineActionKind.ShoppingCheckOff, cancellationToken).ConfigureAwait(false);
		Trip = List is { Status: ShoppingListStatus.Open }
			? await ReadAsync(Endpoints.ListTrip(List.Id), cancellationToken).ConfigureAwait(false)
			: null;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records a check-off and, when the server refused it at once because the line changed, says so on the screen: the
	/// tick would otherwise only disappear.
	/// </summary>
	/// <param name="label">What the person sees while it waits.</param>
	/// <param name="build">Creates the call.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded on the phone.</returns>
	private async Task<bool> RecordCheckAsync(
		string label,
		Func<Guid, DateTimeOffset, ApiRequest<ShoppingListView>> build,
		CancellationToken cancellationToken)
	{
		var operationId = Guid.Empty;
		var recorded = await RecordAsync(
			OfflineActionKind.ShoppingCheckOff,
			label,
			(id, at) =>
			{
				operationId = id;
				return build(id, at);
			},
			cancellationToken).ConfigureAwait(false);
		var queue = await Services.Outbox.ReadAsync(cancellationToken).ConfigureAwait(false);
		if (queue.Actions.Any(action => action.OperationId == operationId && string.Equals(action.Code, LineChangedCode, StringComparison.Ordinal)))
		{
			Say($"Error.{LineChangedCode}", isProblem: true);
		}

		return recorded;
	}

	/// <summary>
	/// Finds the check-off of a line that is still on the phone.
	/// </summary>
	/// <param name="line">The line of the list.</param>
	/// <returns>The queued change of the line that is not sent yet, or <see langword="null"/>.</returns>
	private OfflineAction? PendingFor(ShoppingLineView line) =>
		pending.LastOrDefault(action => action.Path.Contains($"/lines/{line.StableId}/", StringComparison.Ordinal));
	#endregion
}
