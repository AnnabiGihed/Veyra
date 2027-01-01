namespace Veyra.Domain.Tests.Features.Supplements;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the limits of an item and when a dose is planned.
/// </summary>
public sealed class SupplementTests
{
	#region Static Instances
	/// <summary>
	/// Vitamin D twice on Mondays.
	/// </summary>
	private static readonly SupplementDetails Details = new(
		"Vitamin D", SupplementKind.Supplement, SupplementOrigin.SelfChosen, "1 drop", Weekdays.Monday, [new TimeOnly(20, 0), new TimeOnly(8, 0)], true);
	#endregion

	#region Planning Tests
	/// <summary>
	/// Verifies that the times are ordered and a dose is planned only then.
	/// </summary>
	[Fact]
	public void IsPlanned_DayAndTime_MustMatch()
	{
		var item = Supplement.Create(AccountId.New(), Details).Value;
		var monday = new DateOnly(2027, 1, 4);

		Assert.Equal([new TimeOnly(8, 0), new TimeOnly(20, 0)], item.Times);
		Assert.True(item.IsPlanned(monday, new TimeOnly(8, 0)));
		Assert.False(item.IsPlanned(monday, new TimeOnly(9, 0)));
		Assert.False(item.IsPlanned(monday.AddDays(1), new TimeOnly(8, 0)));
		item.Archive();
		Assert.False(item.IsPlanned(monday, new TimeOnly(8, 0)));
	}

	/// <summary>
	/// Verifies that an item needs a name, a day and at most six times.
	/// </summary>
	[Fact]
	public void Create_InvalidDetails_IsRefused()
	{
		var seven = Enumerable.Range(1, 7).Select(hour => new TimeOnly(hour, 0)).ToList();

		Assert.True(Supplement.Create(AccountId.New(), Details with { Name = " " }).IsFailure);
		Assert.True(Supplement.Create(AccountId.New(), Details with { Weekdays = Weekdays.None }).IsFailure);
		Assert.True(Supplement.Create(AccountId.New(), Details with { Times = seven }).IsFailure);
	}
	#endregion
}
