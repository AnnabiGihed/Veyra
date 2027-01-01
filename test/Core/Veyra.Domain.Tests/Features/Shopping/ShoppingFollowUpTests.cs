namespace Veyra.Domain.Tests.Features.Shopping;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Retail;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the trip times, the kept check marks and the promotion rule.
/// </summary>
public sealed class ShoppingFollowUpTests
{
	#region Static Instances
	/// <summary>
	/// The local time the trip is planned at, a Saturday morning.
	/// </summary>
	private static readonly DateTime Saturday = new(2027, 1, 9, 8, 0, 0, DateTimeKind.Unspecified);
	#endregion

	#region Trip Tests
	/// <summary>
	/// Work until the shop closes leaves a slot before work.
	/// </summary>
	[Fact]
	public void Plan_WorkUntilClosing_ShopsBeforeWork()
	{
		var suggestion = TripPlanner.Plan(Inputs(new TimeSpanOfWork(new(12, 0), new(20, 0)), new(8, 0)));

		Assert.Equal(new TripSlot(new(2027, 1, 9), new(10, 0)), suggestion.Trip);
		var late = TripPlanner.Plan(Inputs(new TimeSpanOfWork(new(9, 30), new(20, 0)), new(8, 0)));
		Assert.Equal(new TripSlot(new(2027, 1, 9), new(9, 0)), late.Trip);
		Assert.Contains(TripReason.BeforeWork, late.Reasons);
		Assert.DoesNotContain(TripReason.AfterWork, late.Reasons);
	}

	/// <summary>
	/// A day whose opening hours are all work is refused.
	/// </summary>
	[Fact]
	public void Plan_WorkCoversOpening_TakesAnotherDay()
	{
		var suggestion = TripPlanner.Plan(Inputs(new TimeSpanOfWork(new(8, 0), new(20, 0)), new(8, 0)));

		Assert.NotEqual(new DateOnly(2027, 1, 9), suggestion.Trip?.Date);
	}

	/// <summary>
	/// A free day keeps the preferred time.
	/// </summary>
	[Fact]
	public void Plan_WithoutWork_KeepsThePreferredTime()
	{
		var suggestion = TripPlanner.Plan(Inputs(null, new(8, 0)));

		Assert.Equal(new TripSlot(new(2027, 1, 9), new(10, 0)), suggestion.Trip);
	}
	#endregion

	#region List Tests
	/// <summary>
	/// A check stays while the amount to buy falls, stays or rises; a rise adds a line for the rest.
	/// </summary>
	[Fact]
	public void Regenerate_CheckedLine_StaysCheckedAndAsksOnlyTheRest()
	{
		var ingredient = Guid.CreateVersion7();
		var list = ShoppingList.Create(new AccountId(Guid.CreateVersion7()), new(2027, 1, 9), new(2027, 1, 15), "mark", [Draft(ingredient, 500)], DateTimeOffset.UnixEpoch).Value;
		list.BuyAsShown(list.Lines.Single().StableId, 2m, DateTimeOffset.UnixEpoch);

		list.Regenerate([Draft(ingredient, 500) with { FromPurchases = 500 }], "mark", new HashSet<Guid>());
		list.Regenerate([Draft(ingredient, 200) with { FromPurchases = 200 }], "mark", new HashSet<Guid>());

		Assert.Equal((true, 2m, 500m), (list.Lines.Single().IsChecked, list.Lines.Single().ActualPriceEur, list.Lines.Single().ToBuy));
		list.Regenerate([Draft(ingredient, 700) with { FromPurchases = 500 }], "mark", new HashSet<Guid>());
		Assert.Equal(200m, Assert.Single(list.Lines, line => !line.IsChecked).ToBuy);
		Assert.Equal(500m, Assert.Single(list.Lines, line => line.IsChecked).ToBuy);
	}
	#endregion

	#region Price Tests
	/// <summary>
	/// A promotion must be cheaper than the shelf price, in cents, for a sensible number of packs and not be over.
	/// </summary>
	/// <param name="price">The promotion price.</param>
	/// <param name="minimum">The packs it asks for.</param>
	/// <param name="endDays">When it ends, seen from the observation.</param>
	/// <param name="isValid">The expected verdict.</param>
	[Theory]
	[InlineData("1.50", 1, 1, true)]
	[InlineData("2.00", 1, 1, false)]
	[InlineData("0", 1, 1, false)]
	[InlineData("1.505", 1, 1, false)]
	[InlineData("1.50", 0, 1, false)]
	[InlineData("1.50", 101, 1, false)]
	[InlineData("1.50", 1, -1, false)]
	public void IsConsistentWith_Promotion_JudgesIt(string price, int minimum, int endDays, bool isValid)
	{
		var seen = DateTimeOffset.UnixEpoch;
		var promotion = new Promotion(decimal.Parse(price, System.Globalization.CultureInfo.InvariantCulture), seen.AddDays(endDays), minimum, false);

		Assert.Equal(isValid, promotion.IsConsistentWith(2m, seen));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds a Saturday on which the shop is open from nine to eight.
	/// </summary>
	/// <param name="work">The working hours of that day.</param>
	/// <param name="opens">When the shop opens on the other days.</param>
	/// <returns>The inputs.</returns>
	private static TripInputs Inputs(TimeSpanOfWork? work, TimeOnly opens)
	{
		var workDays = new Dictionary<DateOnly, TimeSpanOfWork>();
		if (work is not null)
		{
			workDays[DateOnly.FromDateTime(Saturday)] = work;
		}

		IReadOnlyList<OpeningHours> hours = [.. Enum.GetValues<DayOfWeek>().Select(day => new OpeningHours(day, day == DayOfWeek.Saturday ? new(9, 0) : opens, new(20, 0)))];
		return new TripInputs(Saturday, DayOfWeek.Saturday, new(10, 0), workDays, [hours], null, false);
	}

	/// <summary>
	/// A needed amount of one ingredient.
	/// </summary>
	/// <param name="ingredient">The ingredient.</param>
	/// <param name="needed">The amount.</param>
	/// <returns>The draft.</returns>
	private static LineDraft Draft(Guid ingredient, decimal needed) =>
		new(ingredient, "Rice", needed, 0, QuantityUnit.Gram, null, null, null, Aisle.Other, []);
	#endregion
}
