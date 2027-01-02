namespace Veyra.Domain.Tests.Features.Activity;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that a workout recorded by the person and by a watch counts once.
/// </summary>
public sealed class CountedSessionsTests
{
	#region Static Instances
	/// <summary>
	/// The start of the activity the person logged.
	/// </summary>
	private static readonly DateTimeOffset Start = new(2027, 1, 5, 17, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// The owner of every session.
	/// </summary>
	private static readonly AccountId Owner = AccountId.New();
	#endregion

	#region Overlap Tests
	/// <summary>
	/// Verifies that an imported activity is left out when the logged hour covers at least half of it.
	/// </summary>
	/// <param name="offset">The minutes between the logged start and the imported one.</param>
	/// <param name="minutes">The imported duration.</param>
	/// <param name="isCounted">Whether the imported activity counts too.</param>
	[Theory]
	[InlineData(-5, 70, false)]
	[InlineData(-30, 120, false)]
	[InlineData(-30, 121, true)]
	[InlineData(-60, 180, true)]
	[InlineData(20, 10, false)]
	[InlineData(30, 60, false)]
	[InlineData(31, 60, true)]
	[InlineData(60, 60, true)]
	[InlineData(-90, 60, true)]
	public void From_ImportedNextToLogged_FollowsTheOverlap(int offset, int minutes, bool isCounted)
	{
		var logged = Session(Start, 60, null);
		var imported = Session(Start.AddMinutes(offset), minutes, "watch-1");

		var counted = CountedSessions.From([imported, logged]);

		Assert.Equal(isCounted ? [imported, logged] : [logged], counted);
	}

	/// <summary>
	/// Verifies that two activities the person logged both count, because the app suggests the current time as the end of each.
	/// </summary>
	[Fact]
	public void From_TwoLogged_KeepsBoth()
	{
		ActivitySession[] sessions = [Session(Start, 30, null), Session(Start, 30, null)];

		Assert.Equal(sessions, CountedSessions.From(sessions));
	}

	/// <summary>
	/// Verifies that an imported activity counts when nothing was logged.
	/// </summary>
	[Fact]
	public void From_OnlyImported_KeepsIt()
	{
		ActivitySession[] sessions = [Session(Start, 30, "watch-1")];

		Assert.Equal(sessions, CountedSessions.From(sessions));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a strength session.
	/// </summary>
	/// <param name="start">The start.</param>
	/// <param name="minutes">The duration.</param>
	/// <param name="sourceId">The identifier at the watch, or <see langword="null"/> for a logged one.</param>
	/// <returns>The session.</returns>
	private static ActivitySession Session(DateTimeOffset start, int minutes, string? sourceId)
	{
		var source = sourceId is null ? MeasurementSource.Manual : MeasurementSource.HealthConnect;
		var entry = new SessionEntry(DateOnly.FromDateTime(start.UtcDateTime), ActivityKind.Strength, minutes, start, source, sourceId, null);
		return ActivitySession.Create(Owner, entry, null, Start.AddDays(1)).Value;
	}
	#endregion
}
