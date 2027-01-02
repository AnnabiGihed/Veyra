namespace Veyra.Domain.Features.Activity;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Chooses which stored activities count, because a watch often records the workout a person logs as well.
/// </summary>
public static class CountedSessions
{
	#region Constants
	/// <summary>
	/// The part of the imported activity that the logged one has to cover, as a divisor: two stands for half of it. A person
	/// rarely starts the watch and the app in the same minute, and a short exercise during a long hike must not hide the hike.
	/// </summary>
	private const int OverlapDivisor = 2;
	#endregion

	#region Public Methods
	/// <summary>
	/// Leaves out the imported activities the person logged too. What the person logged is kept, because it holds the
	/// exercises and the kind they chose.
	/// </summary>
	/// <param name="sessions">The stored activities. Pass the days around the one shown too: a workout can pass midnight.</param>
	/// <returns>The activities that count, in the same order.</returns>
	public static IReadOnlyList<ActivitySession> From(IReadOnlyList<ActivitySession> sessions)
	{
		ArgumentNullException.ThrowIfNull(sessions);
		var logged = sessions.Where(session => session.Source != MeasurementSource.HealthConnect).ToList();
		return [.. sessions.Where(session => session.Source != MeasurementSource.HealthConnect || !logged.Exists(other => IsCovered(session, other)))];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether a logged activity describes an imported one. The kind is not compared, because watches often name it
	/// differently.
	/// </summary>
	/// <param name="imported">The imported activity.</param>
	/// <param name="logged">The logged activity.</param>
	/// <returns>Whether the logged activity covers at least half of the imported one.</returns>
	private static bool IsCovered(ActivitySession imported, ActivitySession logged)
	{
		var start = imported.StartedAtUtc > logged.StartedAtUtc ? imported.StartedAtUtc : logged.StartedAtUtc;
		var importedEnd = imported.StartedAtUtc.AddMinutes(imported.Minutes);
		var loggedEnd = logged.StartedAtUtc.AddMinutes(logged.Minutes);
		var end = importedEnd < loggedEnd ? importedEnd : loggedEnd;
		return (end - start) * OverlapDivisor >= TimeSpan.FromMinutes(imported.Minutes);
	}
	#endregion
}
