namespace Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Recommends a sleep need from the published range of the age group and, when enough nights are logged, the
///               person's own pattern inside that range. The sources are in docs/reference/planning-policies.md.
/// </summary>
public static class SleepNeedGuide
{
	#region Constants
	/// <summary>
	/// How many days of logged nights count; four weeks hold several nights of each kind and still describe the present.
	/// </summary>
	public const int HistoryDays = 28;

	/// <summary>
	/// The youngest age with a range here.
	/// </summary>
	private const int TeenagerAge = 13;

	/// <summary>
	/// The age from which the range for adults applies.
	/// </summary>
	private const int AdultAge = 18;

	/// <summary>
	/// The age from which the range for older adults applies.
	/// </summary>
	private const int SeniorAge = 65;

	/// <summary>
	/// The recommendation is rounded to this, because sleep cannot be planned by the minute.
	/// </summary>
	private const int StepMinutes = 15;
	#endregion

	#region Public Methods
	/// <summary>
	/// Finds the age group of a person.
	/// </summary>
	/// <param name="age">The age in whole years.</param>
	/// <returns>The group, or <see langword="null"/> for a child under 13.</returns>
	public static SleepAgeGroup? FindAgeGroup(int age) => age switch
	{
		>= SeniorAge => SleepAgeGroup.Senior,
		>= AdultAge => SleepAgeGroup.Adult,
		>= TeenagerAge => SleepAgeGroup.Teenager,
		_ => null,
	};

	/// <summary>
	/// Recommends a sleep need. Without a usable pattern it is the middle of the range.
	/// </summary>
	/// <param name="ageGroup">The age group.</param>
	/// <param name="settings">The saved sleep profile with the work week, or <see langword="null"/>; without it nights cannot be told apart.</param>
	/// <param name="logs">The nights logged in the last <see cref="HistoryDays"/> days.</param>
	/// <returns>The recommendation with its reasons.</returns>
	public static SleepRecommendation Recommend(SleepAgeGroup ageGroup, SleepSettings? settings, IEnumerable<SleepLog> logs)
	{
		ArgumentNullException.ThrowIfNull(logs);
		var nights = logs.GroupBy(log => log.Date).Select(SleepLog.Preferred).ToList();
		var (minimum, maximum) = RangeOf(ageGroup);
		var pattern = settings is null ? null : SleepPattern.Find(settings, nights);
		var need = pattern?.WeekAverageMinutes ?? ((minimum + maximum) / 2);
		var rounded = (int)Math.Round((double)need / StepMinutes, MidpointRounding.AwayFromZero) * StepMinutes;
		return new SleepRecommendation(ageGroup, minimum, maximum, Math.Clamp(rounded, minimum, maximum), nights.Count, pattern);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the published range of an age group in minutes.
	/// </summary>
	/// <param name="ageGroup">The age group.</param>
	/// <returns>The shortest and the longest recommended sleep.</returns>
	/// <exception cref="ArgumentOutOfRangeException">The group has no range.</exception>
	private static (int Minimum, int Maximum) RangeOf(SleepAgeGroup ageGroup) => ageGroup switch
	{
		SleepAgeGroup.Teenager => (480, 600),
		SleepAgeGroup.Adult => (420, 540),
		SleepAgeGroup.Senior => (420, 480),
		_ => throw new ArgumentOutOfRangeException(nameof(ageGroup), ageGroup, "The age group has no recommended range."),
	};
	#endregion
}
