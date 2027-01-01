namespace Veyra.Shared.Tests.Components;

using Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks where Back leads from every kind of screen.
/// </summary>
public sealed class ScreenTrailTests
{
	#region Tests
	/// <summary>
	/// Today is where the app starts, so Back leaves it.
	/// </summary>
	[Fact]
	public void FindPrevious_OnToday_IsNothing() => Assert.Null(Visit("").FindPrevious(""));

	/// <summary>
	/// Back follows the links the person used.
	/// </summary>
	[Fact]
	public void FindPrevious_AfterLinks_IsTheScreenBefore() =>
		Assert.Equal("health", Visit("", "health", "health/guidance").FindPrevious("health"));

	/// <summary>
	/// Going back to a screen forgets what came after it, so that Back never goes round in circles.
	/// </summary>
	[Fact]
	public void FindPrevious_ScreenVisitedAgain_IsTheScreenBeforeItsFirstVisit() =>
		Assert.Equal("", Visit("", "health", "health/guidance", "health").FindPrevious("health"));

	/// <summary>
	/// Today ends every trail.
	/// </summary>
	[Fact]
	public void FindPrevious_TodayReachedByLink_IsNothing() => Assert.Null(Visit("settings", "alarms", "").FindPrevious(""));

	/// <summary>
	/// A section opened directly leads to Today.
	/// </summary>
	[Fact]
	public void FindPrevious_SectionOpenedDirectly_IsToday() => Assert.Equal("", Visit("water").FindPrevious("water"));

	/// <summary>
	/// A part of a section opened directly leads to its section.
	/// </summary>
	[Fact]
	public void FindPrevious_PartOpenedDirectly_IsItsSection() =>
		Assert.Equal("shopping", Visit("shopping/preferences").FindPrevious("shopping"));

	/// <summary>
	/// Going back from a part that was opened directly leads to its section and then to Today, not to the part again.
	/// </summary>
	[Fact]
	public void Leave_PartOpenedDirectly_SectionThenLeadsToToday()
	{
		var trail = Visit("shopping/preferences");

		trail.Leave();
		trail.Follow("shopping");

		Assert.Equal("", trail.FindPrevious("shopping"));
	}

	/// <summary>
	/// A section from the navigation does not lead back to the section before it.
	/// </summary>
	[Fact]
	public void Restart_BeforeSection_ForgetsTheSectionBefore()
	{
		var trail = Visit("", "meals");

		trail.Restart();
		trail.Follow("shopping");

		Assert.Equal("", trail.FindPrevious("shopping"));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Opens screens one after another by their links.
	/// </summary>
	/// <param name="paths">Their addresses.</param>
	/// <returns>The trail.</returns>
	private static ScreenTrail Visit(params string[] paths)
	{
		var trail = new ScreenTrail();
		foreach (var path in paths)
		{
			trail.Follow(path);
		}

		return trail;
	}
	#endregion
}
