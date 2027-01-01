namespace Veyra.Domain.Tests.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the clock change rule of ADR-0018 in Brussels.
/// </summary>
public sealed class LocalTimeResolverTests
{
	#region Resolve Tests
	/// <summary>
	/// Verifies that a missing time becomes the first valid instant after the gap.
	/// </summary>
	[Fact]
	public void Resolve_SpringGap_GivesEndOfGap()
	{
		var resolved = LocalTimeResolver.Resolve(new DateTime(2027, 3, 28, 2, 30, 0, DateTimeKind.Unspecified), PlanningExamples.Brussels);

		Assert.Equal(new ResolvedTime(PlanningExamples.Utc(new DateOnly(2027, 3, 28), 1, 0), ClockChange.Skipped), resolved);
	}

	/// <summary>
	/// Verifies that a repeated time becomes the earlier instant.
	/// </summary>
	[Fact]
	public void Resolve_AutumnOverlap_GivesEarlierInstant()
	{
		var resolved = LocalTimeResolver.Resolve(new DateTime(2027, 10, 31, 2, 30, 0, DateTimeKind.Unspecified), PlanningExamples.Brussels);

		Assert.Equal(new ResolvedTime(PlanningExamples.Utc(new DateOnly(2027, 10, 31), 0, 30), ClockChange.Repeated), resolved);
	}

	/// <summary>
	/// Verifies an ordinary time.
	/// </summary>
	[Fact]
	public void Resolve_OrdinaryTime_HasNoClockChange()
	{
		var resolved = LocalTimeResolver.Resolve(new DateTime(2027, 1, 11, 7, 0, 0, DateTimeKind.Unspecified), PlanningExamples.Brussels);

		Assert.Equal(new ResolvedTime(PlanningExamples.Utc(PlanningExamples.Monday, 6, 0), ClockChange.None), resolved);
	}
	#endregion
}
