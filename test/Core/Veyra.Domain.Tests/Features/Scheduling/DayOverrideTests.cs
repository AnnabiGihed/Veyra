namespace Veyra.Domain.Tests.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the rules of date overrides.
/// </summary>
public sealed class DayOverrideTests
{
	#region Create Tests
	/// <summary>
	/// Verifies that incomplete changes are refused.
	/// </summary>
	/// <param name="kind">The kind.</param>
	/// <param name="extraMinutes">The extra commute.</param>
	[Theory]
	[InlineData(DayOverrideKind.EarlyStart, 0)]
	[InlineData(DayOverrideKind.LateStart, 0)]
	[InlineData(DayOverrideKind.Disruption, 0)]
	[InlineData(DayOverrideKind.Disruption, 241)]
	public void Create_IncompleteChange_Fails(DayOverrideKind kind, int extraMinutes)
	{
		var created = DayOverride.Create(PlanningExamples.Account, PlanningExamples.Monday, new DayChange(kind, null, extraMinutes));

		Assert.Equal(ScheduleErrors.OverrideInvalid, created.Error);
	}

	/// <summary>
	/// Verifies that values a kind does not use are not kept.
	/// </summary>
	[Fact]
	public void Create_Leave_KeepsNoTimeOrCommute()
	{
		var created = DayOverride.Create(PlanningExamples.Account, PlanningExamples.Monday, new DayChange(DayOverrideKind.Leave, new TimeOnly(8, 0), 30));

		Assert.Equal(new DayChange(DayOverrideKind.Leave, null, 0), created.Value.ToChange());
	}
	#endregion

	#region Date Tests
	/// <summary>
	/// Verifies the window of dates that can be changed.
	/// </summary>
	/// <param name="offset">Days from today.</param>
	/// <param name="expected">Whether the date is allowed.</param>
	[Theory]
	[InlineData(-32, false)]
	[InlineData(-31, true)]
	[InlineData(366, true)]
	[InlineData(367, false)]
	public void IsAllowedDate_Offset_FollowsTheWindow(int offset, bool expected) =>
		Assert.Equal(expected, DayOverride.IsAllowedDate(PlanningExamples.Monday.AddDays(offset), PlanningExamples.Monday));
	#endregion
}
