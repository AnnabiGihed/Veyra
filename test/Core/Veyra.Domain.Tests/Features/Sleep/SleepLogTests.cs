namespace Veyra.Domain.Tests.Features.Sleep;

using Veyra.Domain.Features.Sleep;
using Veyra.Domain.Tests.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies logged nights and their weekly summary.
/// </summary>
public sealed class SleepLogTests
{
	#region Create Tests
	/// <summary>
	/// Verifies the limits of the length of a night.
	/// </summary>
	/// <param name="minutes">The length.</param>
	/// <param name="isAccepted">Whether it is accepted.</param>
	[Theory]
	[InlineData(29, false)]
	[InlineData(30, true)]
	[InlineData(1080, true)]
	[InlineData(1081, false)]
	public void Create_Duration_IsLimited(int minutes, bool isAccepted)
	{
		var created = SleepLog.Create(PlanningExamples.Account, Entry(PlanningExamples.Monday, minutes));

		Assert.Equal(isAccepted, created.IsSuccess);
	}

	/// <summary>
	/// Verifies that only imports name a source record and ratings stay in range.
	/// </summary>
	[Fact]
	public void Create_BadSourceOrQuality_Fails()
	{
		var entry = Entry(PlanningExamples.Monday, 400);

		Assert.Equal(SleepLogErrors.SourceInvalid, SleepLog.Create(PlanningExamples.Account, entry with { SourceId = "x" }).Error);
		Assert.Equal(SleepLogErrors.SourceInvalid, SleepLog.Create(PlanningExamples.Account, entry with { Source = SleepSource.HealthConnect }).Error);
		Assert.Equal(SleepLogErrors.QualityInvalid, SleepLog.Create(PlanningExamples.Account, entry with { Quality = 6 }).Error);
	}
	#endregion

	#region Summary Tests
	/// <summary>
	/// Verifies that a date counts once, with the manual log first, and that only the week counts.
	/// </summary>
	[Fact]
	public void From_Week_CountsOneLogPerDate()
	{
		var monday = PlanningExamples.Monday;
		var manual = SleepLog.Create(PlanningExamples.Account, Entry(monday, 400)).Value;
		var imported = SleepLog.Create(PlanningExamples.Account, Entry(monday, 500) with { Source = SleepSource.HealthConnect, SourceId = "a" }).Value;
		var later = SleepLog.Create(PlanningExamples.Account, Entry(monday.AddDays(7), 500)).Value;

		var summary = SleepWeekSummary.From(monday, [imported, manual, later], [new PlannedNight(monday, 480)]);

		Assert.Equal(new SleepWeekSummary(monday, 1, 400, 480), summary);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a manual night of a length.
	/// </summary>
	/// <param name="date">The wake date.</param>
	/// <param name="minutes">The length.</param>
	/// <returns>The entry.</returns>
	private static SleepEntry Entry(DateOnly date, int minutes)
	{
		var woke = PlanningExamples.Utc(date, 6, 0);
		return new SleepEntry(date, woke.AddMinutes(-minutes), woke, SleepSource.Manual, null, 3);
	}
	#endregion
}
