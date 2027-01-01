namespace Veyra.Domain.Tests.Features.Hydration;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies reminder pacing, the daily allowance and the limits of a drink.
/// </summary>
public sealed class WaterPacingTests
{
	#region Static Instances
	/// <summary>
	/// Reminders from seven to ten in the evening, at most three.
	/// </summary>
	private static readonly HydrationDetails Choices = HydrationDetails.Default with { RemindersEnabled = true, MaxRemindersPerDay = 3 };
	#endregion

	#region Pacing Tests
	/// <summary>
	/// Verifies that reminders are spread evenly over the waking hours.
	/// </summary>
	[Fact]
	public void Slots_WakingHours_SpreadEvenly()
	{
		var times = WaterPacing.Slots(Choices, 2000);

		Assert.Equal([new TimeOnly(10, 45), new TimeOnly(14, 30), new TimeOnly(18, 15)], times);
	}

	/// <summary>
	/// Verifies that nothing follows a target of nothing or switched off reminders.
	/// </summary>
	/// <param name="targetMl">The target.</param>
	/// <param name="isEnabled">Whether reminders are on.</param>
	[Theory]
	[InlineData(0, true)]
	[InlineData(2000, false)]
	public void Slots_NothingToRemind_ReturnsEmpty(int targetMl, bool isEnabled) =>
		Assert.Empty(WaterPacing.Slots(Choices with { RemindersEnabled = isEnabled }, targetMl));

	/// <summary>
	/// Verifies that the quiet hours carry no reminder.
	/// </summary>
	[Fact]
	public void Slots_QuietHours_AreSkipped()
	{
		var choices = Choices with { QuietFrom = new TimeOnly(12, 0), QuietTo = new TimeOnly(14, 0), MaxRemindersPerDay = 12 };

		var times = WaterPacing.Slots(choices, 3000);

		Assert.Equal(12, times.Count);
		Assert.All(times, time => Assert.False(time.IsBetween(new TimeOnly(12, 0), new TimeOnly(14, 0))));
	}

	/// <summary>
	/// Verifies that a smaller target than the cap allows means fewer reminders.
	/// </summary>
	[Fact]
	public void Slots_SmallTarget_RemindsOnce() => Assert.Single(WaterPacing.Slots(Choices, 200));

	/// <summary>
	/// Verifies that a reminder is settled by the reached target or by a drink shortly before it, and by nothing else.
	/// </summary>
	/// <param name="amountMl">What was drunk.</param>
	/// <param name="minutesBefore">How long before the reminder; negative for after it.</param>
	/// <param name="isSettled">Whether the reminder is settled.</param>
	[Theory]
	[InlineData(2000, 600, true)]
	[InlineData(2000, -60, true)]
	[InlineData(250, 44, true)]
	[InlineData(250, 45, false)]
	[InlineData(250, -1, false)]
	public void IsSettled_Drink_SettlesNearbyOrOnTarget(int amountMl, int minutesBefore, bool isSettled)
	{
		var at = new DateTimeOffset(2027, 1, 11, 12, 0, 0, TimeSpan.Zero);
		var consumedAt = at.AddMinutes(-minutesBefore);
		var drink = WaterEntry.Create(AccountId.New(), consumedAt, new DateOnly(2027, 1, 11), amountMl, WaterSource.Custom, at.AddDays(1)).Value;

		Assert.Equal(isSettled, WaterPacing.IsSettled(at, 2000, [drink], []));
	}
	#endregion

	#region Allowance Tests
	/// <summary>
	/// Verifies the exercise steps, the cap, heat and the professional maximum.
	/// </summary>
	/// <param name="minutes">The exercise.</param>
	/// <param name="isHot">Whether it is hot.</param>
	/// <param name="maximumMl">The professional maximum.</param>
	/// <param name="expected">The target.</param>
	[Theory]
	[InlineData(29, false, null, 2000)]
	[InlineData(60, false, null, 2700)]
	[InlineData(300, false, null, 3000)]
	[InlineData(0, true, null, 2500)]
	[InlineData(60, true, 2200, 2200)]
	public void Adjust_Day_AddsWithinLimits(int minutes, bool isHot, int? maximumMl, int expected) =>
		Assert.Equal(expected, WaterAllowance.Adjust(2000, minutes, isHot, maximumMl, HealthPolicy.Draft));
	#endregion

	#region Entry Tests
	/// <summary>
	/// Verifies the limits of one drink.
	/// </summary>
	/// <param name="amountMl">The amount.</param>
	/// <param name="isAllowed">Whether it is accepted.</param>
	[Theory]
	[InlineData(9, false)]
	[InlineData(10, true)]
	[InlineData(3000, true)]
	[InlineData(3001, false)]
	public void Create_Amount_IsBounded(int amountMl, bool isAllowed)
	{
		var now = DateTimeOffset.UnixEpoch;

		var created = WaterEntry.Create(AccountId.New(), now, new DateOnly(1970, 1, 1), amountMl, WaterSource.Custom, now);

		Assert.Equal(isAllowed, created.IsSuccess);
	}
	#endregion

	#region Planned Day Tests
	/// <summary>
	/// Verifies that the hours of a planned day replace the chosen ones, also past midnight, and keep the quiet hours.
	/// </summary>
	[Fact]
	public void AwakeBetween_PlannedDay_PacesInsidePlanAndOutsideQuietHours()
	{
		var choices = Choices with { QuietFrom = new TimeOnly(12, 0), QuietTo = new TimeOnly(20, 0) };

		var planned = choices.AwakeBetween(new TimeOnly(11, 0), new TimeOnly(1, 0));
		var times = WaterPacing.Slots(planned, 2000);

		Assert.Equal((new TimeOnly(11, 0), new TimeOnly(1, 0)), (planned.WakingFrom, planned.WakingTo));
		Assert.Equal(3, times.Count);
		Assert.All(times, time => Assert.True(time.IsBetween(new TimeOnly(11, 0), new TimeOnly(1, 0)) && !time.IsBetween(new TimeOnly(12, 0), new TimeOnly(20, 0))));
	}
	#endregion
}
