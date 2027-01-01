namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Estimates what is physically left of the pantry and of the bought lines, and what the meals from today on
///              can take of it. The same food is never counted twice: bought food that the person also entered in the
///              pantry by hand counts as the pantry entry.
/// </summary>
/// <remarks>
/// Where the information is ambiguous the estimate is low, so that too much is asked rather than too little: any amount
/// added to the pantry on or after the day of a purchase is taken to be that purchase, and past meals use food that was
/// there on their day even when they may have been cooked from something else. What it cannot know can still ask too
/// little: a pantry entry changed without being set to what is really in it keeps what was used since it was last set;
/// food used up or thrown away from the basket without a planned meal stays; and deleting the pantry entry of bought
/// food, unlike setting it to zero, makes the purchase count again.
/// </remarks>
public sealed class StockEstimate
{
	#region Constants
	/// <summary>
	/// The stored decimals of an amount.
	/// </summary>
	private const int StoredDecimals = 3;
	#endregion

	#region Fields
	/// <summary>
	/// What the pantry has left.
	/// </summary>
	private readonly PantryStock pantry;

	/// <summary>
	/// What the purchases have left.
	/// </summary>
	private readonly PantryStock purchased;

	/// <summary>
	/// The weight of a piece per ingredient, to compare pieces with grams.
	/// </summary>
	private readonly IReadOnlyDictionary<Guid, decimal?> gramsPerPiece;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="StockEstimate"/> class.
	/// </summary>
	/// <param name="holdings">The pantry entries.</param>
	/// <param name="purchases">The bought lines that are not in the pantry yet.</param>
	/// <param name="gramsPerPiece">The weight of a piece per ingredient that has one.</param>
	public StockEstimate(IReadOnlyList<PantryHolding> holdings, IReadOnlyList<PurchasedStock> purchases, IReadOnlyDictionary<Guid, decimal?> gramsPerPiece)
	{
		ArgumentNullException.ThrowIfNull(holdings);
		ArgumentNullException.ThrowIfNull(purchases);
		ArgumentNullException.ThrowIfNull(gramsPerPiece);
		this.gramsPerPiece = gramsPerPiece;
		pantry = new PantryStock(holdings.Select(holding => holding.Lot));
		purchased = new PantryStock(NotEnteredByHand(holdings, purchases));
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Lets the meals take their food in day order whatever their unit, pantry first. Meals before the first asked day
	/// only use food up; a meal of that day is still to come. The food taken is gone for the next call.
	/// </summary>
	/// <param name="needs">All the meals, from the first day that may have used food.</param>
	/// <param name="askedFrom">The first day whose meals are asked for.</param>
	/// <returns>Per ingredient and unit with a meal that is asked for, the need of those meals and what covers it.</returns>
	public IReadOnlyDictionary<(Guid IngredientId, QuantityUnit Unit), NeedEstimate> Cover(IReadOnlyList<PlannedNeed> needs, DateOnly askedFrom)
	{
		ArgumentNullException.ThrowIfNull(needs);
		Dictionary<(Guid IngredientId, QuantityUnit Unit), NeedEstimate> asked = [];
		foreach (var need in needs.OrderBy(need => need.Day))
		{
			var stocked = Take(pantry, need, need.Quantity);
			var bought = Take(purchased, need, need.Quantity - stocked);
			if (need.Day >= askedFrom)
			{
				var earlier = asked.GetValueOrDefault((need.IngredientId, need.Unit)) ?? new NeedEstimate(0, 0, 0);
				asked[(need.IngredientId, need.Unit)] = new NeedEstimate(earlier.Needed + need.Quantity, earlier.FromStock + stocked, earlier.FromPurchases + bought);
			}
		}

		return asked.ToDictionary(entry => entry.Key, entry => Rounded(entry.Value));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Rounds to the stored decimals without letting the cover exceed the need.
	/// </summary>
	/// <param name="sum">The exact sums.</param>
	/// <returns>The rounded sums.</returns>
	private static NeedEstimate Rounded(NeedEstimate sum)
	{
		var needed = Math.Round(sum.Needed, StoredDecimals);
		var fromStock = Math.Min(needed, Math.Round(sum.FromStock, StoredDecimals));
		return new NeedEstimate(needed, fromStock, Math.Min(needed - fromStock, Math.Round(sum.FromPurchases, StoredDecimals)));
	}

	/// <summary>
	/// Takes food for one meal.
	/// </summary>
	/// <param name="stock">Where from.</param>
	/// <param name="need">The meal.</param>
	/// <param name="quantity">The most to take.</param>
	/// <returns>What was taken.</returns>
	private decimal Take(PantryStock stock, PlannedNeed need, decimal quantity) =>
		stock.Take(need.IngredientId, quantity, need.Unit, need.Day, gramsPerPiece.GetValueOrDefault(need.IngredientId));

	/// <summary>
	/// Reduces each purchase by what was added to the pantry on or after its day; each added amount counts once.
	/// </summary>
	/// <param name="holdings">The pantry entries.</param>
	/// <param name="purchases">The bought lines.</param>
	/// <returns>What is in the basket only, per need.</returns>
	private List<StockLot> NotEnteredByHand(IReadOnlyList<PantryHolding> holdings, IReadOnlyList<PurchasedStock> purchases)
	{
		var added = holdings
			.SelectMany(holding => holding.Additions.Select(addition => (holding.Lot, addition.Day, addition.Quantity)))
			.Select(entry => (entry.Day, Stock: new PantryStock([entry.Lot with { Quantity = entry.Quantity, ExpiresOn = null, ValidFrom = null }])))
			.ToList();
		List<StockLot> left = [];

		// Latest first: an older purchase could take the added amounts that are the only ones a newer one may take.
		foreach (var purchase in purchases.OrderByDescending(purchase => purchase.Day))
		{
			var quantity = purchase.Quantity;
			foreach (var entry in added.Where(entry => entry.Day >= purchase.Day))
			{
				quantity -= entry.Stock.Take(purchase.IngredientId, quantity, purchase.Unit, purchase.Day, gramsPerPiece.GetValueOrDefault(purchase.IngredientId));
			}

			left.Add(new StockLot(purchase.NeedIngredientId, quantity, purchase.Unit, null, purchase.Day));
		}

		return left;
	}
	#endregion
}
