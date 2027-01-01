namespace Veyra.Domain.Tests.Features.Shopping;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Retail;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies pack choice, list recomputation and the trip suggestion.
/// </summary>
public sealed class ShoppingRulesTests
{
	#region Static Instances
	/// <summary>
	/// The first day of the test lists, a Friday.
	/// </summary>
	private static readonly DateOnly Today = new(2027, 1, 15);

	/// <summary>
	/// The moment of the checks.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);
	#endregion

	#region Tests
	/// <summary>
	/// The product of a preferred chain with the least left over is chosen.
	/// </summary>
	[Fact]
	public void Choose_Options_PrefersChainThenLeastLeftover()
	{
		var preferred = Guid.CreateVersion7();
		var small = new PackOption(Guid.CreateVersion7(), preferred, 250);
		var large = new PackOption(Guid.CreateVersion7(), preferred, 1000);
		var elsewhere = new PackOption(Guid.CreateVersion7(), Guid.CreateVersion7(), 600);

		var choice = PackChooser.Choose([large, elsewhere, small], 600, new HashSet<Guid> { preferred });

		Assert.Equal(new PackChoice(small.ProductId, 250, 3), choice);
	}

	/// <summary>
	/// Recomputing keeps identifiers, check-offs and own lines.
	/// </summary>
	[Fact]
	public void Regenerate_SameNeed_KeepsIdentifierAndCheck()
	{
		var rice = Guid.CreateVersion7();
		var list = ShoppingList.Create(AccountId.New(), Today, Today.AddDays(6), "a", [Draft(rice, 100)], Now).Value;
		var line = list.Lines.Single();
		list.BuyAsShown(line.StableId, 1.5m, Now);
		var own = list.AddLine(Draft(null, 1)).Value;

		list.Regenerate([Draft(rice, 100)], "b", new HashSet<Guid>());

		Assert.True(list.Lines.Single(candidate => candidate.StableId == line.StableId).IsChecked);
		Assert.Contains(list.Lines, candidate => candidate.StableId == own);
	}

	/// <summary>
	/// A closed list cannot be changed.
	/// </summary>
	[Fact]
	public void Complete_Twice_IsRefused()
	{
		var list = ShoppingList.Create(AccountId.New(), Today, Today, "a", [], Now).Value;

		Assert.True(list.Complete(10, Now).IsSuccess);
		Assert.Equal(ShoppingErrors.ListClosed, list.Skip(Now).Error);
	}

	/// <summary>
	/// Work moves the trip to after work, within opening hours, with one follow-up for what stays open.
	/// </summary>
	[Fact]
	public void Plan_WorkDay_GoesAfterWork()
	{
		var saturday = Today.AddDays(1);
		var work = new Dictionary<DateOnly, TimeSpanOfWork> { [saturday] = new(new TimeOnly(9, 0), new TimeOnly(19, 0)) };
		IReadOnlyList<OpeningHours> hours = [.. Enum.GetValues<DayOfWeek>().Select(day => new OpeningHours(day, new TimeOnly(8, 0), new TimeOnly(20, 0)))];

		var suggestion = TripPlanner.Plan(new TripInputs(Today.ToDateTime(new TimeOnly(12, 0)), DayOfWeek.Saturday, new TimeOnly(10, 0), work, [hours], null, true));

		Assert.Equal(new TripSlot(saturday, new TimeOnly(19, 0)), suggestion.Trip);
		Assert.Contains(TripReason.AfterWork, suggestion.Reasons);
		Assert.NotNull(suggestion.FollowUp);
	}

	/// <summary>
	/// Food that spoils moves the trip before its first use.
	/// </summary>
	[Fact]
	public void Plan_EarlyPerishableUse_GoesEarlier()
	{
		var suggestion = TripPlanner.Plan(new TripInputs(
			Today.ToDateTime(new TimeOnly(8, 0)),
			DayOfWeek.Saturday,
			new TimeOnly(10, 0),
			new Dictionary<DateOnly, TimeSpanOfWork>(),
			[],
			Today,
			false));

		Assert.Equal(Today, suggestion.Trip?.Date);
		Assert.Contains(TripReason.BeforePerishableUse, suggestion.Reasons);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds a need.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="needed">The amount.</param>
	/// <returns>The draft.</returns>
	private static LineDraft Draft(Guid? ingredientId, decimal needed) =>
		new(ingredientId, "Item", needed, 0, QuantityUnit.Gram, null, null, null, Aisle.Other, []);
	#endregion
}
