namespace Veyra.Application.Features.Shopping;

using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Pantry;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Retail;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Computes the lines of a list from the planned meals, the pantry, what was bought and the products.
/// </summary>
/// <param name="demand">The needs of the meals.</param>
/// <param name="pantry">The pantry.</param>
/// <param name="products">The products.</param>
/// <param name="stores">The stores.</param>
/// <param name="preferences">The shopping choices.</param>
/// <param name="catalog">The catalogue.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="calendar">Tells the local date and time zone of the account.</param>
public sealed class ShoppingListBuilder(
	IMealDemandReader demand,
	IPantryRepository pantry,
	IProductRepository products,
	IStoreRepository stores,
	IShoppingPreferencesRepository preferences,
	CatalogReader catalog,
	IFeatureGate featureGate,
	AccountCalendar calendar)
{
	#region Public Methods
	/// <summary>
	/// Computes the lines of what the meals of the window from today on still ask to buy. Meals before the window or before
	/// today only use food up, from the day the list was made, today or the first purchase, whichever is earliest, when
	/// that is before the window.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="from">The first day of the window.</param>
	/// <param name="to">The last day.</param>
	/// <param name="madeOn">The local date the list is or was made on.</param>
	/// <param name="purchases">What the bought lines of the list hold; none for a new list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The meal plan revisions read and the lines.</returns>
	public async Task<(string Mark, IReadOnlyList<LineDraft> Drafts)> BuildAsync(
		AccountId accountId,
		DateOnly from,
		DateOnly to,
		DateOnly madeOn,
		IReadOnlyList<PurchasedStock> purchases,
		CancellationToken cancellationToken)
	{
		var needs = await DemandAsync(accountId, from, to, cancellationToken).ConfigureAwait(false);
		var today = await calendar.TodayAsync(accountId, cancellationToken).ConfigureAwait(false);

		// Food eaten before the list starts is gone too, and stays gone when those days are over.
		var first = purchases.Select(purchase => purchase.Day).Append(today).Append(madeOn).Append(from).Min();
		var earlier = first < from
			? await DemandAsync(accountId, first, from.AddDays(-1), cancellationToken).ConfigureAwait(false)
			: MealDemand.None;
		var holdings = await HoldingsAsync(accountId, cancellationToken).ConfigureAwait(false);
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var language = await catalog.LanguageAsync(accountId, cancellationToken).ConfigureAwait(false);
		var chains = await PreferredChainsAsync(accountId, cancellationToken).ConfigureAwait(false);
		var sold = await products.ListByIngredientsAsync([.. needs.Entries.Select(entry => entry.IngredientId).Distinct()], cancellationToken).ConfigureAwait(false);

		var entries = earlier.Entries.Concat(needs.Entries)
			.Select(entry => InBaseUnit(entry, ingredients.GetValueOrDefault(entry.IngredientId)))
			.ToList();
		var estimate = new StockEstimate(holdings, purchases, ingredients.ToDictionary(entry => entry.Key, entry => entry.Value.GramsPerPiece));
		var askedFrom = today > from ? today : from;
		var estimates = estimate.Cover([.. entries.Select(entry => new PlannedNeed(entry.IngredientId, entry.Unit, entry.UseOn, entry.Quantity))], askedFrom);
		var drafts = Drafts(entries.Where(entry => entry.UseOn >= askedFrom), estimates, new DraftSources(ingredients, language, chains, sold));
		return (needs.Mark, [.. drafts.OrderBy(draft => draft.Aisle).ThenBy(draft => draft.Name, StringComparer.Ordinal)]);
	}

	/// <summary>
	/// Gives the pack of a product the person chose for a line.
	/// </summary>
	/// <param name="line">The line.</param>
	/// <param name="productId">The product.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The pack in the unit of the line, or nothing when the product does not supply its ingredient.</returns>
	public async Task<PackOption?> OptionAsync(ShoppingLine line, Guid productId, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(line);
		var product = await products.FindAsync(new ProductId(productId), cancellationToken).ConfigureAwait(false);
		if (product?.IngredientId is not { } supplied || supplied != line.IngredientId)
		{
			return null;
		}

		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		return Option(product, line.Unit, ingredients.GetValueOrDefault(supplied));
	}

	/// <summary>
	/// Suggests a pack of another ingredient for the amount of a line.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="line">The line.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The choice, or nothing when no pack fits.</returns>
	public async Task<PackChoice?> PackAsync(AccountId accountId, Guid ingredientId, ShoppingLine line, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(line);
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var ingredient = ingredients.GetValueOrDefault(ingredientId);
		var chains = await PreferredChainsAsync(accountId, cancellationToken).ConfigureAwait(false);
		var sold = await products.ListByIngredientsAsync([ingredientId], cancellationToken).ConfigureAwait(false);
		return PackChooser.Choose(sold.Select(product => Option(product, line.Unit, ingredient)).OfType<PackOption>(), line.ToBuy, chains);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Makes one line per ingredient and unit, with the pack that fits what the pantry and the purchases do not cover.
	/// </summary>
	/// <param name="asked">The needs from the first asked day on, in the unit of their ingredient.</param>
	/// <param name="estimates">What is needed and covered, per ingredient and unit.</param>
	/// <param name="sources">What names, sorts and packages a line.</param>
	/// <returns>The lines, in the order the needs first appear.</returns>
	private static List<LineDraft> Drafts(
		IEnumerable<DemandEntry> asked,
		IReadOnlyDictionary<(Guid IngredientId, QuantityUnit Unit), NeedEstimate> estimates,
		DraftSources sources)
	{
		List<LineDraft> drafts = [];
		foreach (var group in asked.GroupBy(entry => (entry.IngredientId, entry.Unit)))
		{
			var ingredient = sources.Ingredients.GetValueOrDefault(group.Key.IngredientId);
			var covered = estimates[group.Key];
			var options = sources.Sold.Where(product => product.IngredientId == group.Key.IngredientId)
				.Select(product => Option(product, group.Key.Unit, ingredient))
				.OfType<PackOption>();
			var pack = PackChooser.Choose(options, covered.Needed - covered.FromStock - covered.FromPurchases, sources.PreferredChains);
			drafts.Add(new LineDraft(
				IngredientId: group.Key.IngredientId,
				Name: ingredient?.Name.For(sources.Language) ?? string.Empty,
				Needed: covered.Needed,
				FromStock: covered.FromStock,
				Unit: group.Key.Unit,
				ProductId: pack?.ProductId,
				PackQuantity: pack?.Quantity,
				Packs: pack?.Packs,
				Aisle: ingredient?.Aisle ?? Aisle.Other,
				SubstituteIds: [.. group.SelectMany(entry => entry.SubstituteIds).Distinct()])
			{
				FromPurchases = covered.FromPurchases,
			});
		}

		return drafts;
	}

	/// <summary>
	/// Expresses the content of a product in the unit of a line.
	/// </summary>
	/// <param name="product">The product.</param>
	/// <param name="unit">The unit of the line.</param>
	/// <param name="ingredient">The ingredient.</param>
	/// <returns>The pack, or nothing when the units do not fit.</returns>
	private static PackOption? Option(Product product, QuantityUnit unit, IngredientDetails? ingredient)
	{
		var content = UnitConverter.Convert(product.PackQuantity, product.PackUnit, unit, ingredient?.GramsPerPiece);

		// Unrounded, so that a content without an exact value does not cost a pack too many; views round what they show.
		return content.IsSuccess ? new PackOption(product.Id.Value, product.ChainId, content.Value) : null;
	}

	/// <summary>
	/// Expresses a need in the unit of its ingredient, so that pieces and grams add up.
	/// </summary>
	/// <param name="entry">The need.</param>
	/// <param name="ingredient">The ingredient.</param>
	/// <returns>The need, unchanged when it cannot be expressed.</returns>
	private static DemandEntry InBaseUnit(DemandEntry entry, IngredientDetails? ingredient)
	{
		if (ingredient is null)
		{
			return entry;
		}

		var unit = UnitConverter.From(ingredient.Unit);
		var converted = UnitConverter.Convert(entry.Quantity, entry.Unit, unit, ingredient.GramsPerPiece);
		return converted.IsSuccess ? entry with { Quantity = converted.Value, Unit = unit } : entry;
	}

	/// <summary>
	/// Reads the needs of the planned meals, only while meals are on.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="first">The first day.</param>
	/// <param name="last">The last day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The needs.</returns>
	private async Task<MealDemand> DemandAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken) =>
		await IsOnAsync(accountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false)
			? await demand.ReadAsync(accountId, first, last, cancellationToken).ConfigureAwait(false)
			: MealDemand.None;

	/// <summary>
	/// Checks whether a feature is on.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="feature">The feature.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when it is.</returns>
	private async Task<bool> IsOnAsync(AccountId accountId, VeyraFeature feature, CancellationToken cancellationToken) =>
		(await featureGate.EnsureActiveAsync(accountId, feature, cancellationToken).ConfigureAwait(false)).IsSuccess;

	/// <summary>
	/// Reads the pantry entries of catalogue ingredients, only while the pantry is on.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The holdings.</returns>
	private async Task<IReadOnlyList<PantryHolding>> HoldingsAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		if (!await IsOnAsync(accountId, VeyraFeature.Pantry, cancellationToken).ConfigureAwait(false))
		{
			return [];
		}

		var zone = await calendar.GetZoneAsync(accountId, cancellationToken).ConfigureAwait(false);
		var items = await pantry.ListAllAsync(accountId, cancellationToken).ConfigureAwait(false);
		return [.. items.Select(item => PantryHolding.From(item, zone)).OfType<PantryHolding>()];
	}

	/// <summary>
	/// Gives the chains of the preferred stores.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The chains.</returns>
	private async Task<IReadOnlySet<Guid>> PreferredChainsAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var own = await preferences.FindAsync(accountId, cancellationToken).ConfigureAwait(false);
		var preferred = await stores.ListByIdsAsync(own?.Details.StoreIds ?? [], cancellationToken).ConfigureAwait(false);
		return preferred.Select(store => store.ChainId.Value).ToHashSet();
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Carries what names, sorts and packages a computed line, so that the steps share one set of loaded data.
	/// </summary>
	/// <param name="Ingredients">Every ingredient by identifier.</param>
	/// <param name="Language">The language the lines are named in.</param>
	/// <param name="PreferredChains">The chains of the preferred stores.</param>
	/// <param name="Sold">The products that supply the needed ingredients.</param>
	private sealed record DraftSources(
		IReadOnlyDictionary<Guid, IngredientDetails> Ingredients,
		AppLanguage Language,
		IReadOnlySet<Guid> PreferredChains,
		IReadOnlyList<Product> Sold);
	#endregion
}
