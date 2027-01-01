namespace Veyra.Domain.Tests.Features.Shopping;

using System.Globalization;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Plays one random history of a week of one drink, counted in grams or in pieces of 100 grams, for a person
///              far ahead of UTC and a list that may start after meals. The test keeps the food that is physically there
///              apart from what the application is told, and checks that this food and the list cover the coming meals.
/// </summary>
/// <remarks>
/// The person is assumed to set a pantry entry to what is really in it whenever they change it, and to keep the entry of
/// bought food when throwing that food away. What they removed, and the difference they chose when they set an amount,
/// is theirs to go without.
/// </remarks>
internal sealed class ShoppingHistory
{
	#region Constants
	/// <summary>
	/// The days of the week.
	/// </summary>
	private const int Days = 7;

	/// <summary>
	/// The grams of one piece, of which the amounts of meals, stock and edits are multiples.
	/// </summary>
	private const int Step = 100;

	/// <summary>
	/// The grams of a pack, when the history buys packs.
	/// </summary>
	private const int PackGrams = 300;

	/// <summary>
	/// The actions of one history.
	/// </summary>
	private const int Actions = 40;

	/// <summary>
	/// The number of equally likely choices of the next action.
	/// </summary>
	private const int Choices = 17;
	#endregion

	#region Static Instances
	/// <summary>
	/// The ingredient the meals ask for.
	/// </summary>
	private static readonly Guid Milk = Guid.CreateVersion7();

	/// <summary>
	/// The ingredient offered as a substitute.
	/// </summary>
	private static readonly Guid OatDrink = Guid.CreateVersion7();

	/// <summary>
	/// The first day of the week.
	/// </summary>
	private static readonly DateOnly Monday = new(2026, 12, 14);

	/// <summary>
	/// A zone whose day starts long before the day in UTC.
	/// </summary>
	private static readonly TimeZoneInfo Zone = TimeZoneInfo.CreateCustomTimeZone("ahead", TimeSpan.FromHours(13), "ahead", "ahead");

	/// <summary>
	/// The grams per piece of both drinks.
	/// </summary>
	private static readonly Dictionary<Guid, decimal?> GramsPerPiece = new() { [Milk] = Step, [OatDrink] = Step };
	#endregion

	#region Fields
	/// <summary>
	/// The seeded source.
	/// </summary>
	private readonly Random random;

	/// <summary>
	/// Whether the person never edits or removes, so that nothing excuses a shortage.
	/// </summary>
	private readonly bool keepsAmounts;

	/// <summary>
	/// Whether the lines suggest packs.
	/// </summary>
	private readonly bool buysPacks;

	/// <summary>
	/// The first day of the list, on or after the day it was made.
	/// </summary>
	private readonly int firstDay;

	/// <summary>
	/// The grams each day's meals need.
	/// </summary>
	private readonly decimal[] meals = new decimal[Days];

	/// <summary>
	/// The unit each day's meals are written in.
	/// </summary>
	private readonly QuantityUnit[] units = new QuantityUnit[Days];

	/// <summary>
	/// The food that is physically there.
	/// </summary>
	private readonly List<Portion> food = [];

	/// <summary>
	/// The pantry as the application knows it.
	/// </summary>
	private readonly List<PantryItem> pantry = [];

	/// <summary>
	/// The checks made offline and not received yet: the line, its day, and the line as the person saw it.
	/// </summary>
	private readonly List<(Guid LineId, int Day, SeenLine Seen)> unsent = [];

	/// <summary>
	/// The substitutes refused now.
	/// </summary>
	private readonly HashSet<Guid> refused = [];

	/// <summary>
	/// The grams the person chose to go without when they last set the amount of a line.
	/// </summary>
	private readonly Dictionary<Guid, decimal> lowered = [];

	/// <summary>
	/// What happened, for the failure message.
	/// </summary>
	private readonly List<string> steps = [];

	/// <summary>
	/// The list under test.
	/// </summary>
	private readonly ShoppingList list;

	/// <summary>
	/// The current day of the week.
	/// </summary>
	private int today;

	/// <summary>
	/// The grams of the lines the person removed.
	/// </summary>
	private decimal removed;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ShoppingHistory"/> class with a week of one meal.
	/// </summary>
	/// <param name="random">The seeded source.</param>
	public ShoppingHistory(Random random)
	{
		this.random = random;
		keepsAmounts = random.Next(2) == 0;
		buysPacks = random.Next(2) == 0;
		firstDay = random.Next(3);
		Array.Fill(units, QuantityUnit.Gram);
		var stocked = random.Next(0, 6) * Step;
		if (stocked > 0)
		{
			food.Add(new Portion(stocked, false, null) { Entry = Store(Milk, stocked, -1) });
		}

		var day = random.Next(firstDay, Days);
		meals[day] = random.Next(1, 8) * Step;
		steps.Add(Text($"pantry {stocked}, week {string.Join('/', meals)}, list from {firstDay}, packs {buysPacks}"));
		var from = Monday.AddDays(firstDay);
		list = ShoppingList.Create(AccountId.New(), from, Monday.AddDays(Days - 1), "mark", Drafts([]), DateTimeOffset.UnixEpoch).Value;
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Plays the history.
	/// </summary>
	/// <returns>The first broken rule with the steps that led to it, or nothing.</returns>
	public string? Play()
	{
		for (var action = 0; action < Actions; action++)
		{
			var broken = Act();
			if (broken is not null)
			{
				return string.Join(Environment.NewLine, steps.Append(broken));
			}
		}

		return null;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Formats a step the same way on every machine.
	/// </summary>
	/// <param name="text">The step.</param>
	/// <returns>The text.</returns>
	private static string Text(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);

	/// <summary>
	/// Shows a line in a failure message.
	/// </summary>
	/// <param name="line">The line.</param>
	/// <returns>The text.</returns>
	private static string Describe(ShoppingLine line) =>
		Text($"[{(line.IsChecked ? "x" : " ")} {(line.ReplacedIngredientId is null ? "milk" : "oat")} {line.Unit} buy {line.ToBuy} need {line.Needed} stock {line.FromStock} {line.Edits}]");

	/// <summary>
	/// Gives noon of a day where the person lives.
	/// </summary>
	/// <param name="day">The day of the week.</param>
	/// <returns>The instant.</returns>
	private static DateTimeOffset At(int day) => new(Monday.AddDays(day).ToDateTime(new TimeOnly(12, 0)), Zone.BaseUtcOffset);

	/// <summary>
	/// Gives the grams of an amount in a unit.
	/// </summary>
	/// <param name="unit">The unit.</param>
	/// <param name="quantity">The amount.</param>
	/// <returns>The grams.</returns>
	private static decimal Grams(QuantityUnit unit, decimal quantity) => unit == QuantityUnit.Piece ? quantity * Step : quantity;

	/// <summary>
	/// Gives the amount of some grams in a unit.
	/// </summary>
	/// <param name="unit">The unit.</param>
	/// <param name="grams">The grams.</param>
	/// <returns>The amount.</returns>
	private static decimal InUnit(QuantityUnit unit, decimal grams) => unit == QuantityUnit.Piece ? grams / Step : grams;

	/// <summary>
	/// Gives the grams a line shows as needed beyond the pantry.
	/// </summary>
	/// <param name="line">The line.</param>
	/// <returns>The grams.</returns>
	private static decimal Shown(ShoppingLine line) => Grams(line.Unit, Math.Max(0, line.Needed - line.FromStock));

	/// <summary>
	/// Describes a pantry entry of an ingredient.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="unit">The unit of the entry.</param>
	/// <param name="grams">The amount.</param>
	/// <returns>The description.</returns>
	private static PantryItemDetails Details(Guid ingredientId, QuantityUnit unit, decimal grams) =>
		new(ingredientId, null, InUnit(unit, grams), unit, null, StorageKind.Ambient);

	/// <summary>
	/// Picks one of the two units.
	/// </summary>
	/// <returns>The unit.</returns>
	private QuantityUnit AnyUnit() => random.Next(3) == 0 ? QuantityUnit.Piece : QuantityUnit.Gram;

	/// <summary>
	/// Adds a pantry entry, in either unit.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="grams">The amount.</param>
	/// <param name="day">The day of the week.</param>
	/// <returns>The entry.</returns>
	private PantryItem Store(Guid ingredientId, decimal grams, int day)
	{
		var item = PantryItem.Create(AccountId.New(), Details(ingredientId, AnyUnit(), grams), AdjustmentReason.Corrected, At(day)).Value;
		pantry.Add(item);
		return item;
	}

	/// <summary>
	/// Sets the pantry entry of a portion to what is really in it.
	/// </summary>
	/// <param name="portion">The portion with an entry.</param>
	private void Record(Portion portion)
	{
		var entry = portion.Entry;
		if (entry?.IngredientId is { } ingredient && Grams(entry.Unit, entry.Quantity) != portion.Amount)
		{
			Assert.True(entry.Change(Details(ingredient, entry.Unit, portion.Amount), AdjustmentReason.Corrected, At(today)).IsSuccess);
			steps.Add(Text($"pantry entry set to {portion.Amount}"));
		}
	}

	/// <summary>
	/// Shows the whole list in a failure message.
	/// </summary>
	/// <returns>The text.</returns>
	private string State() =>
		string.Join(' ', list.Lines.Select(Describe)) + string.Join(' ', list.Dismissed.Select(need => Text($" removed {need.ToBuy} {need.Unit}")));

	/// <summary>
	/// Gives everything a second computation must leave alone.
	/// </summary>
	/// <returns>The text.</returns>
	private string Snapshot() =>
		string.Join(';', list.Lines.Select(line => Text($"{line.StableId} {line.IngredientId} {line.Needed} {line.FromStock} {line.ToBuy} {line.Packs} {line.IsChecked} {line.Edits}")))
		+ string.Join(';', list.Dismissed);

	/// <summary>
	/// Does one thing a person or the calendar does.
	/// </summary>
	/// <returns>The rule the action broke, or nothing.</returns>
	private string? Act()
	{
		var line = list.Lines.Count == 0 ? null : list.Lines.ElementAt(random.Next(list.Lines.Count));
		switch (random.Next(Choices))
		{
			case 0:
				ChangeMeal();
				break;
			case 1:
			case 2:
				Buy(line);
				break;
			case 3:
				Uncheck(line);
				break;
			case 4 when !keepsAmounts:
				Edit(line);
				break;
			case 5 when !keepsAmounts:
				Remove(line);
				break;
			case 6:
				Substitute(line);
				break;
			case 7:
				NextDay();
				break;
			case 8:
				Refuse();
				break;
			case 9:
				AddStock();
				break;
			case 10:
				EnterPurchase();
				break;
			case 11:
				CorrectEntry();
				break;
			case 12:
				ThrowAway();
				break;
			case 13:
				Synchronize();
				break;
			default:
				return Recompute();
		}

		return null;
	}

	/// <summary>
	/// Adds or drops the meal of a coming day.
	/// </summary>
	private void ChangeMeal()
	{
		var day = random.Next(today, Days);
		meals[day] = meals[day] > 0 ? 0 : random.Next(1, 8) * Step;
		units[day] = AnyUnit();
		steps.Add(Text($"day {day} meal {meals[day]} g in {units[day]}"));
	}

	/// <summary>
	/// Buys what a line asks, in whole packs when it suggests them; the check reaches the application at once or later.
	/// </summary>
	/// <param name="line">The line picked.</param>
	private void Buy(ShoppingLine? line)
	{
		if (line is not { IsChecked: false } || unsent.Exists(check => check.LineId == line.StableId))
		{
			return;
		}

		var amount = line.Packs is { } packs && line.ToBuy > 0 ? packs * PackGrams : Grams(line.Unit, line.ToBuy);
		food.Add(new Portion(amount, line.IngredientId == OatDrink, line.StableId));
		var seen = new SeenLine(line.IngredientId, line.ProductId, line.ToBuy, line.Packs);
		if (random.Next(3) == 0)
		{
			unsent.Add((line.StableId, today, seen));
			steps.Add(Text($"buy {amount} g offline: {Describe(line)}"));
		}
		else
		{
			Assert.True(list.Buy(line.StableId, seen, null, At(today)).IsSuccess);
			steps.Add(Text($"buy {amount} g: {Describe(line)}"));
		}
	}

	/// <summary>
	/// Receives the checks made offline, whatever became of their lines meanwhile. A check of a line that was given the
	/// other drink is refused: the bought food is there, and the application never records it.
	/// </summary>
	private void Synchronize()
	{
		foreach (var (lineId, day, seen) in unsent)
		{
			var line = list.Lines.FirstOrDefault(candidate => candidate.StableId == lineId);
			if (line is not { IsChecked: false })
			{
				continue;
			}

			var bought = list.Buy(lineId, seen, null, At(day));
			Assert.Equal(line.IngredientId == seen.IngredientId, bought.IsSuccess);
			if (bought.IsFailure)
			{
				food.Last(portion => portion.LineId == lineId).IsRefused = true;
			}

			steps.Add(Text($"{(bought.IsSuccess ? "received" : "refused")} check of day {day}: {Describe(line)}"));
		}

		unsent.Clear();
	}

	/// <summary>
	/// Puts an untouched purchase back.
	/// </summary>
	/// <param name="line">The line picked.</param>
	private void Uncheck(ShoppingLine? line)
	{
		if (line is not { IsChecked: true } || food.Exists(portion => portion.LineId == line.StableId && !portion.IsUntouched))
		{
			return;
		}

		food.RemoveAll(portion => portion.LineId == line.StableId);
		Assert.True(list.Uncheck(line.StableId).IsSuccess);
		steps.Add("uncheck " + Describe(line));
	}

	/// <summary>
	/// Edits the amount of a line.
	/// </summary>
	/// <param name="line">The line picked.</param>
	private void Edit(ShoppingLine? line)
	{
		if (line is null)
		{
			return;
		}

		var grams = random.Next(1, 8) * Step;
		var difference = Math.Max(0, Shown(line) - grams);
		if (list.EditLine(line.StableId, InUnit(line.Unit, grams), null).IsSuccess)
		{
			lowered[line.StableId] = difference;
			steps.Add(Text($"edit to {grams} g: {Describe(line)}"));
		}
	}

	/// <summary>
	/// Removes a line that is not in the basket.
	/// </summary>
	/// <param name="line">The line picked.</param>
	private void Remove(ShoppingLine? line)
	{
		if (line is { IsChecked: false } && list.RemoveLine(line.StableId).IsSuccess)
		{
			// Removing a line gives up the need it showed.
			removed += Math.Max(Grams(line.Unit, line.ToBuy), Shown(line));
			lowered.Remove(line.StableId);
			steps.Add("remove " + Describe(line));
		}
	}

	/// <summary>
	/// Swaps milk and the oat drink on a line that is not in the basket.
	/// </summary>
	/// <param name="line">The line picked.</param>
	private void Substitute(ShoppingLine? line)
	{
		if (line is not { IsChecked: false })
		{
			return;
		}

		var target = line.IngredientId == Milk ? OatDrink : Milk;
		var details = new IngredientDetails(new LocalizedText("Drink", null, null), new Nutrients(0, 0, 0, 0, 0, 0, 0, 0), [], [], [], [], MeasureUnit.Gram, null, null, Aisle.Dairy, false, null);
		var rules = new DietaryRules([], [], [], [], GuidanceExclusions.None);
		if (!refused.Contains(target) && list.ReplaceLine(line.StableId, new LineReplacement(target, details, "Drink", null), rules).IsSuccess)
		{
			steps.Add("substitute: " + Describe(line));
		}
	}

	/// <summary>
	/// Refuses the oat drink, or allows it again.
	/// </summary>
	private void Refuse()
	{
		if (!refused.Remove(OatDrink))
		{
			refused.Add(OatDrink);
		}

		steps.Add(refused.Count == 0 ? "oat allowed" : "oat refused");
	}

	/// <summary>
	/// Cooks the meal of the day from whatever is there, and lets the day pass. The pantry is updated only sometimes.
	/// </summary>
	private void NextDay()
	{
		if (today == Days - 1)
		{
			return;
		}

		var left = meals[today];
		List<Portion> used = [];
		foreach (var portion in food.Where(IsUsable).OrderBy(_ => random.Next()).ToList())
		{
			var taken = Math.Min(left, portion.Amount);
			if (taken > 0)
			{
				portion.Amount -= taken;
				left -= taken;
				used.Add(portion);
			}
		}

		today++;
		steps.Add(Text($"cooked {meals[today - 1] - left}; day is now {today}"));
		foreach (var portion in used.Where(_ => random.Next(2) == 0))
		{
			Record(portion);
		}
	}

	/// <summary>
	/// Puts food from elsewhere in the pantry.
	/// </summary>
	private void AddStock()
	{
		var amount = random.Next(1, 6) * Step;
		food.Add(new Portion(amount, false, null) { Entry = Store(Milk, amount, today) });
		steps.Add(Text($"stored {amount}"));
	}

	/// <summary>
	/// Enters food from the basket in the pantry by hand.
	/// </summary>
	private void EnterPurchase()
	{
		var portion = Pick(candidate => candidate.Entry is null && candidate.Amount > 0);
		if (portion is not null)
		{
			portion.Entry = Store(portion.IsOat ? OatDrink : Milk, portion.Amount, today);
			steps.Add(Text($"entered purchase of {portion.Amount}"));
		}
	}

	/// <summary>
	/// Corrects a pantry entry to what is in it, sometimes after adding to it.
	/// </summary>
	private void CorrectEntry()
	{
		var portion = Pick(candidate => candidate.Entry is not null);
		if (portion is not null)
		{
			portion.Amount += random.Next(2) == 0 ? random.Next(1, 4) * Step : 0;
			Record(portion);
		}
	}

	/// <summary>
	/// Throws the food of a pantry entry away. The entry of food that was never on the list is sometimes deleted.
	/// </summary>
	private void ThrowAway()
	{
		var portion = Pick(candidate => candidate.Entry is not null && candidate.Amount > 0);
		if (portion?.Entry is not { } entry)
		{
			return;
		}

		portion.Amount = 0;
		if (portion.LineId is null && random.Next(2) == 0)
		{
			pantry.Remove(entry);
			food.Remove(portion);
			steps.Add("pantry entry deleted");
		}
		else
		{
			Record(portion);
		}
	}

	/// <summary>
	/// Picks one portion.
	/// </summary>
	/// <param name="fits">Which portions may be picked.</param>
	/// <returns>The portion, or nothing when none fits.</returns>
	private Portion? Pick(Func<Portion, bool> fits)
	{
		var candidates = food.Where(fits).ToList();
		return candidates.Count == 0 ? null : candidates[random.Next(candidates.Count)];
	}

	/// <summary>
	/// Tells whether the person may eat a portion.
	/// </summary>
	/// <param name="portion">The portion.</param>
	/// <returns><see langword="true"/> unless it is a refused oat drink.</returns>
	private bool IsUsable(Portion portion) => !portion.IsOat || !refused.Contains(OatDrink);

	/// <summary>
	/// Gives the grams the meals of the list from today on need.
	/// </summary>
	/// <returns>The grams.</returns>
	private decimal Coming() => meals.Skip(Math.Max(today, firstDay)).Sum();

	/// <summary>
	/// Computes the lines from what the application knows, reading the meals the way it does.
	/// </summary>
	/// <param name="purchases">What the bought lines hold.</param>
	/// <returns>The computed lines.</returns>
	private List<LineDraft> Drafts(IReadOnlyList<PurchasedStock> purchases)
	{
		var holdings = pantry.Select(item => PantryHolding.From(item, Zone)).OfType<PantryHolding>().ToList();
		var estimate = new StockEstimate(holdings, purchases, GramsPerPiece);

		// The list is made on the Monday, so every meal of the week may have used food.
		var needs = Enumerable.Range(0, Days)
			.Where(day => meals[day] > 0)
			.Select(day => new PlannedNeed(Milk, units[day], Monday.AddDays(day), InUnit(units[day], meals[day])))
			.ToList();
		return
		[
			.. estimate.Cover(needs, Monday.AddDays(Math.Max(today, firstDay)))
				.OrderBy(entry => entry.Key.Unit)
				.Select(entry => Draft(entry.Key.Unit, entry.Value))
		];
	}

	/// <summary>
	/// Gives the computed line of one unit.
	/// </summary>
	/// <param name="unit">The unit.</param>
	/// <param name="covered">The need and what covers it.</param>
	/// <returns>The draft, with packs when the history buys them.</returns>
	private LineDraft Draft(QuantityUnit unit, NeedEstimate covered)
	{
		var draft = new LineDraft(Milk, "Milk", covered.Needed, covered.FromStock, unit, ProductId: null, PackQuantity: null, Packs: null, Aisle.Dairy, [OatDrink])
		{
			FromPurchases = covered.FromPurchases,
		};
		if (!buysPacks || draft.ToBuy == 0)
		{
			return draft;
		}

		var size = InUnit(unit, PackGrams);
		return draft with { ProductId = Milk, PackQuantity = size, Packs = (int)Math.Ceiling(draft.ToBuy / size) };
	}

	/// <summary>
	/// Computes the list again, twice, and checks the rules.
	/// </summary>
	/// <returns>The broken rule, or nothing.</returns>
	private string? Recompute()
	{
		var before = BoughtLines();
		Regenerate();
		steps.Add("regenerate: " + State());
		if (!string.Equals(before, BoughtLines(), StringComparison.Ordinal))
		{
			return "a bought line changed";
		}

		var once = Snapshot();
		Regenerate();
		if (!string.Equals(once, Snapshot(), StringComparison.Ordinal))
		{
			return "regenerating twice changed: " + State();
		}

		var hasTwins = list.Lines
			.Where(line => !line.IsChecked && !line.Edits.HasFlag(LineEdits.Quantity))
			.GroupBy(line => line.Unit)
			.Any(group => group.Count() > 1);
		return hasTwins ? "two open lines without an edited amount" : Shortage();
	}

	/// <summary>
	/// Computes the list again once.
	/// </summary>
	private void Regenerate() =>
		Assert.True(list.Regenerate(Drafts(list.Purchases(refused, Zone)), "mark", refused).IsSuccess);

	/// <summary>
	/// Shows what bought lines record.
	/// </summary>
	/// <returns>The text.</returns>
	private string BoughtLines() =>
		string.Join(';', list.Lines.Where(line => line.IsBought).Select(line => Text($"{line.StableId} {line.IngredientId} {line.Needed} {line.ToBuy} {line.CheckedAtUtc}")));

	/// <summary>
	/// The food that is there, less what meals before the list eat, and the lines still to buy cover the meals of the list,
	/// except for what the person removed or chose to lower.
	/// </summary>
	/// <returns>The shortage, or nothing.</returns>
	private string? Shortage()
	{
		// Food whose check was not received or was refused is left out: the application cannot know it, so the list still
		// has to ask for it.
		var there = food
			.Where(portion => IsUsable(portion) && (portion.Entry is not null || (!portion.IsRefused && !unsent.Exists(check => check.LineId == portion.LineId))))
			.Sum(portion => portion.Amount);
		var left = Math.Max(0, there - meals.Take(firstDay).Skip(today).Sum());
		var open = list.Lines.Where(line => !line.IsChecked).Sum(line => Grams(line.Unit, line.ToBuy));
		var givenUp = removed + lowered.Values.Sum();
		return left + open + givenUp >= Coming()
			? null
			: Text($"too little: there {left} + to buy {open} + given up {givenUp} < {Coming()}");
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Is an amount of food that is physically there.
	/// </summary>
	private sealed class Portion
	{
		#region Fields
		/// <summary>
		/// The amount at the start.
		/// </summary>
		private readonly decimal original;
		#endregion

		#region Properties
		/// <summary>
		/// Gets or sets the grams left.
		/// </summary>
		public decimal Amount { get; set; }

		/// <summary>
		/// Gets a value indicating whether it is the oat drink.
		/// </summary>
		public bool IsOat { get; }

		/// <summary>
		/// Gets the line it was bought for, if any.
		/// </summary>
		public Guid? LineId { get; }

		/// <summary>
		/// Gets or sets a value indicating whether the server refused the check of this purchase.
		/// </summary>
		public bool IsRefused { get; set; }

		/// <summary>
		/// Gets or sets the pantry entry that records it, if any.
		/// </summary>
		public PantryItem? Entry { get; set; }

		/// <summary>
		/// Gets a value indicating whether nothing was eaten or entered of it.
		/// </summary>
		public bool IsUntouched => Entry is null && Amount == original;
		#endregion

		#region Constructors
		/// <summary>
		/// Initializes a new instance of the <see cref="Portion"/> class.
		/// </summary>
		/// <param name="amount">The grams.</param>
		/// <param name="isOat">Whether it is the oat drink.</param>
		/// <param name="lineId">The line it was bought for, if any.</param>
		public Portion(decimal amount, bool isOat, Guid? lineId)
		{
			original = amount;
			Amount = amount;
			IsOat = isOat;
			LineId = lineId;
		}
		#endregion
	}
	#endregion
}
