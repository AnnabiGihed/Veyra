namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the food log: the day's entries, search and adding what was eaten.
/// </summary>
/// <param name="services">The shared services.</param>
public sealed class FoodLogViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// Digits from this length on are read as a barcode.
	/// </summary>
	private const int ShortestBarcode = 8;
	#endregion

	#region Properties
	/// <summary>
	/// Gets today's entries and totals.
	/// </summary>
	public DaySummaryView? Day { get; private set; }

	/// <summary>
	/// Gets the meals planned for today that are not eaten or skipped yet.
	/// </summary>
	public IReadOnlyList<MealSlotView> Planned { get; private set; } = [];

	/// <summary>
	/// Gets or sets how many servings of a planned meal were eaten.
	/// </summary>
	public decimal? Portions { get; set; }

	/// <summary>
	/// Gets the logged entry whose quantity is being changed, or <see langword="null"/>.
	/// </summary>
	public FoodEntryView? Edited { get; private set; }

	/// <summary>
	/// Gets or sets the new quantity of <see cref="Edited"/>, in its unit.
	/// </summary>
	public decimal? EditedQuantity { get; set; }

	/// <summary>
	/// Gets the entries that wait for the server.
	/// </summary>
	public IReadOnlyList<OfflineAction> Pending { get; private set; } = [];

	/// <summary>
	/// Gets the foods found.
	/// </summary>
	public IReadOnlyList<FoodItemView> Results { get; private set; } = [];

	/// <summary>
	/// Gets the barcode that no food has yet, so the screen can offer to add it; <see langword="null"/> otherwise.
	/// </summary>
	public string? UnknownBarcode { get; private set; }

	/// <summary>
	/// Gets or sets the words searched.
	/// </summary>
	public string Term { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the amount of the next entry, in the food's unit.
	/// </summary>
	public decimal? Quantity { get; set; }

	/// <summary>
	/// Gets or sets the meal of the next entry.
	/// </summary>
	public MealKind Meal { get; set; } = MealKind.Breakfast;

	/// <summary>
	/// Gets what was logged recently.
	/// </summary>
	public IReadOnlyList<FoodEntryView> Recent { get; private set; } = [];

	/// <summary>
	/// Gets the totals of this week.
	/// </summary>
	public FoodWeekView? Week { get; private set; }

	/// <summary>
	/// Gets or sets the name of a quick entry.
	/// </summary>
	public string QuickName { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the energy of a quick entry.
	/// </summary>
	public decimal? QuickKcal { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Searches the foods.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the results are shown.</returns>
	public async Task SearchAsync(CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(Term))
		{
			return;
		}

		UnknownBarcode = null;
		var term = Term.Trim();
		if (term.Length >= ShortestBarcode && term.All(char.IsAsciiDigit))
		{
			var found = await ChangeAsync(Endpoints.FoodByBarcode(term), cancellationToken).ConfigureAwait(false);
			Results = found.Value is { } food ? [food] : [];
			if (found.Error?.IsNotFound == true)
			{
				UnknownBarcode = term;
				Say("Food.BarcodeUnknown", isProblem: false);
			}
		}
		else
		{
			var result = await ChangeAsync(Endpoints.SearchFoods(term), cancellationToken).ConfigureAwait(false);
			Results = result.Value?.Foods.Items ?? [];
		}

		Notify();
	}

	/// <summary>
	/// Records something eaten now, online or not.
	/// </summary>
	/// <param name="food">The search result that was eaten.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	public Task<bool> AddAsync(FoodItemView food, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(food);
		if (Quantity is not > 0)
		{
			Say("Food.QuantityMissing", isProblem: true);
			return Task.FromResult(false);
		}

		var quantity = Quantity.Value;
		var source = food.IsCustom ? FoodSource.CustomFood : FoodSource.Food;
		return RecordAsync(
			OfflineActionKind.AddFood,
			food.Name,
			(id, at) => Endpoints.LogFood(new LogFoodRequest(id, at, source, food.Id, quantity, food.Unit, Meal, at, null, null, null)),
			cancellationToken);
	}

	/// <summary>
	/// Records a quick entry of energy, which needs no search and therefore works without a connection.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	public async Task<bool> AddQuickAsync(CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(QuickName) || QuickKcal is not { } kcal)
		{
			Say("Food.QuickMissing", isProblem: true);
			return false;
		}

		var name = QuickName.Trim();
		var isRecorded = await RecordAsync(
			OfflineActionKind.AddFood,
			name,
			(id, at) => Endpoints.LogFood(new LogFoodRequest(id, at, FoodSource.QuickAdd, null, 1, null, Meal, at, kcal, null, name)),
			cancellationToken).ConfigureAwait(false);
		if (isRecorded)
		{
			QuickName = string.Empty;
			QuickKcal = null;
			Notify();
		}

		return isRecorded;
	}

	/// <summary>
	/// Records a recent entry again, now and for the chosen meal, also without a connection.
	/// </summary>
	/// <param name="entry">The earlier entry to log again.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	public Task<bool> RepeatAsync(FoodEntryView entry, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(entry);

		// A quick entry has no product behind it, so its energy travels again with it.
		var isQuick = entry.Source == FoodSource.QuickAdd;
		return RecordAsync(
			OfflineActionKind.AddFood,
			entry.Name,
			(id, at) => Endpoints.LogFood(new LogFoodRequest(
				id,
				at,
				entry.Source,
				entry.ReferenceId,
				entry.Quantity,
				isQuick ? null : entry.Unit,
				Meal,
				at,
				isQuick ? entry.Nutrients.Kcal : null,
				isQuick ? entry.Nutrients.Protein : null,
				isQuick ? entry.Name : null)),
			cancellationToken);
	}

	/// <summary>
	/// Copies what was eaten yesterday to today.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task CopyYesterdayAsync(CancellationToken cancellationToken)
	{
		var today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		var body = new CopyFoodDayRequest(Guid.CreateVersion7(), Services.Clock.GetUtcNow(), today.AddDays(-1), null);
		var result = await ChangeAsync(Endpoints.CopyFoodDay(today, body), cancellationToken).ConfigureAwait(false);
		if (result.Value is { } copied)
		{
			await LoadAsync(cancellationToken).ConfigureAwait(false);
			Say(copied.SkippedCount == 0 ? "Food.Copied" : "Food.CopiedPartly", isProblem: copied.SkippedCount > 0);
		}
	}

	/// <summary>
	/// Removes an entry the server has.
	/// </summary>
	/// <param name="id">The entry.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task RemoveAsync(Guid id, CancellationToken cancellationToken) => ApplyAsync(Endpoints.DeleteFoodEntry(id), cancellationToken);

	/// <summary>
	/// Logs a planned meal with the servings that were eaten.
	/// </summary>
	/// <param name="slot">The planned meal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded, on the server or to be sent later.</returns>
	public async Task<bool> LogPlannedAsync(MealSlotView slot, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(slot);
		if (Portions is not > 0)
		{
			Say("Food.QuantityMissing", isProblem: true);
			return false;
		}

		var portions = Portions.Value;
		return await RecordAsync(
			OfflineActionKind.AddFood,
			slot.RecipeName ?? string.Empty,
			(id, at) => Endpoints.LogFood(new LogFoodRequest(id, at, FoodSource.PlannedMeal, slot.StableId, portions, null, slot.Kind, at, null, null, null)),
			cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Starts changing the quantity of a logged entry.
	/// </summary>
	/// <param name="entry">The logged entry to change.</param>
	public void Edit(FoodEntryView entry)
	{
		ArgumentNullException.ThrowIfNull(entry);
		Edited = entry;
		EditedQuantity = entry.Quantity;
		Notify();
	}

	/// <summary>
	/// Leaves the entry as it is.
	/// </summary>
	public void CancelEdit()
	{
		Edited = null;
		Notify();
	}

	/// <summary>
	/// Saves the new quantity; the server recalculates the energy and nutrients.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the server answered.</returns>
	public async Task SaveEditAsync(CancellationToken cancellationToken)
	{
		if (Edited is not { } entry)
		{
			return;
		}

		if (EditedQuantity is not > 0)
		{
			Say("Food.QuantityMissing", isProblem: true);
			return;
		}

		if (await ApplyAsync(Endpoints.UpdateFoodEntry(entry.Id, new UpdateFoodEntryRequest(EditedQuantity.Value, entry.Version)), cancellationToken).ConfigureAwait(false))
		{
			Edited = null;
			Notify();
		}
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Day is not null;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		Day = await ReadAsync(Endpoints.FoodDay(today), cancellationToken).ConfigureAwait(false);
		Pending = await PendingAsync(OfflineActionKind.AddFood, cancellationToken).ConfigureAwait(false);
		if (State is ScreenState.FeatureOff or ScreenState.Failed)
		{
			return;
		}

		var overview = await ReadAsync(Endpoints.Today(), cancellationToken).ConfigureAwait(false);
		Planned = overview?.Meals?.Meals.Where(slot => slot.State == SlotState.Planned && slot.RecipeId is not null).ToList() ?? [];
		Recent = await ReadAsync(Endpoints.RecentFood(), cancellationToken).ConfigureAwait(false) ?? [];
		var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
		Week = await ReadAsync(Endpoints.FoodWeek(monday), cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
