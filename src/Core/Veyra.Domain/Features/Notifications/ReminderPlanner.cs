namespace Veyra.Domain.Features.Notifications;

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns proposed reminders into notifications: category switches, quiet hours, grouping, the water cap and the
///               daily budget. The daily budget wins over everything; within it the order of priority is supplement, routine,
///               meal, shopping, activity, water, weigh-in and check-in. All limits apply to the whole day, past and settled
///               proposals included, so that time passing or an item being completed never brings back a dropped one.
/// </summary>
public static class ReminderPlanner
{
	#region Constants
	/// <summary>
	/// Reminders of one kind within this many minutes of the first one become one notification when grouping is on.
	/// </summary>
	public const int GroupingMinutes = 10;

	/// <summary>
	/// The bytes of an identifier.
	/// </summary>
	private const int IdentifierBytes = 16;
	#endregion

	#region Public Methods
	/// <summary>
	/// Plans the notifications.
	/// </summary>
	/// <param name="candidates">The proposals of the whole days concerned.</param>
	/// <param name="rules">The limits.</param>
	/// <returns>The notifications and the proposals left out that are still to come and not settled.</returns>
	public static ReminderPlan Plan(IEnumerable<ReminderCandidate> candidates, ReminderRules rules)
	{
		ArgumentNullException.ThrowIfNull(candidates);
		ArgumentNullException.ThrowIfNull(rules);
		List<DroppedReminder> dropped = [];
		var allowed = candidates
			.OrderBy(candidate => candidate.AtUtc).ThenBy(candidate => PriorityOf(candidate.Category)).ThenBy(candidate => candidate.SubjectId)
			.GroupBy(candidate => (candidate.Category, candidate.SubjectId, candidate.AtUtc))
			.Select(Merge)
			.Where(candidate => Passes(candidate, rules, dropped))
			.ToList();
		var delivered = Group(allowed, rules.Choices)
			.GroupBy(group => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(group[0].AtUtc, rules.Zone).DateTime))
			.SelectMany(day => WithinBudget(day, rules, dropped))
			.Where(group => group[0].AtUtc > rules.Now && group.Exists(candidate => !candidate.IsSettled))
			.Select(Schedule)
			.OrderBy(reminder => reminder.AtUtc).ThenBy(reminder => PriorityOf(reminder.Category))
			.ToList();
		return new ReminderPlan(delivered, [.. dropped.Where(drop => drop.AtUtc > rules.Now).OrderBy(drop => drop.AtUtc)]);
	}

	/// <summary>
	/// Derives the identifier under which the phone registers a notification.
	/// </summary>
	/// <param name="category">The kind.</param>
	/// <param name="subjectId">The first subject.</param>
	/// <param name="atUtc">The instant.</param>
	/// <returns>The same identifier for the same three values.</returns>
	public static Guid StableId(ReminderCategory category, Guid subjectId, DateTimeOffset atUtc)
	{
		var key = string.Create(CultureInfo.InvariantCulture, $"{(int)category}|{subjectId:N}|{atUtc.UtcTicks}");
		return new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(key)).AsSpan(0, IdentifierBytes));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Keeps one of the proposals for the same kind, subject and instant; two local times inside the hour the spring clock
	/// change skips become one instant and would share an identifier.
	/// </summary>
	/// <param name="same">The proposals that coincide.</param>
	/// <returns>One proposal, settled only when all of them are.</returns>
	private static ReminderCandidate Merge(IEnumerable<ReminderCandidate> same)
	{
		var all = same.ToList();
		return all[0] with { IsSettled = all.TrueForAll(candidate => candidate.IsSettled) };
	}

	/// <summary>
	/// Ranks the kinds; a lower number keeps its place in the budget first.
	/// </summary>
	/// <param name="category">The kind.</param>
	/// <returns>The rank.</returns>
	private static int PriorityOf(ReminderCategory category) => category switch
	{
		ReminderCategory.Supplement => 0,
		ReminderCategory.Routine => 1,
		ReminderCategory.Meal => 2,
		ReminderCategory.Shopping => 3,
		ReminderCategory.Activity => 4,
		ReminderCategory.Water => 5,
		ReminderCategory.WeighIn => 6,
		_ => 7,
	};

	/// <summary>
	/// Applies the category switch and the quiet hours.
	/// </summary>
	/// <param name="candidate">The proposal.</param>
	/// <param name="rules">The limits.</param>
	/// <param name="dropped">Receives the proposal when it is refused.</param>
	/// <returns>True when the proposal stays.</returns>
	private static bool Passes(ReminderCandidate candidate, ReminderRules rules, List<DroppedReminder> dropped)
	{
		var local = TimeOnly.FromDateTime(TimeZoneInfo.ConvertTime(candidate.AtUtc, rules.Zone).DateTime);
		DropReason? reason = null;
		if (!rules.Choices.PreferenceOf(candidate.Category).IsEnabled)
		{
			reason = DropReason.CategoryOff;
		}
		else if (rules.Choices is { QuietFrom: { } from, QuietTo: { } to } && local.IsBetween(from, to))
		{
			reason = DropReason.QuietHours;
		}

		if (reason is { } refused)
		{
			Drop([candidate], refused, dropped);
		}

		return reason is null;
	}

	/// <summary>
	/// Joins the proposals of a grouped kind that lie close together.
	/// </summary>
	/// <param name="candidates">The proposals in time order.</param>
	/// <param name="choices">The choices of the person.</param>
	/// <returns>The notifications to be, each with its proposals.</returns>
	private static List<List<ReminderCandidate>> Group(List<ReminderCandidate> candidates, NotificationSettingsDetails choices)
	{
		List<List<ReminderCandidate>> groups = [];
		Dictionary<ReminderCategory, List<ReminderCandidate>> open = [];
		foreach (var candidate in candidates)
		{
			if (choices.PreferenceOf(candidate.Category).IsGrouped
				&& open.TryGetValue(candidate.Category, out var group)
				&& candidate.AtUtc - group[0].AtUtc <= TimeSpan.FromMinutes(GroupingMinutes))
			{
				group.Add(candidate);
				continue;
			}

			open[candidate.Category] = [candidate];
			groups.Add(open[candidate.Category]);
		}

		return groups;
	}

	/// <summary>
	/// Keeps the notifications of one day that the water cap and the budget allow.
	/// </summary>
	/// <param name="day">The notifications of the day.</param>
	/// <param name="rules">The limits.</param>
	/// <param name="dropped">Receives the refused proposals.</param>
	/// <returns>The notifications that stay.</returns>
	private static List<List<ReminderCandidate>> WithinBudget(IEnumerable<List<ReminderCandidate>> day, ReminderRules rules, List<DroppedReminder> dropped)
	{
		var inTime = day.OrderBy(group => group[0].AtUtc).ToList();
		var overCap = inTime.Where(group => group[0].Category == ReminderCategory.Water).Skip(rules.WaterCap).ToList();
		Drop(overCap.SelectMany(group => group), DropReason.WaterCap, dropped);
		var ranked = inTime.Except(overCap).OrderBy(group => PriorityOf(group[0].Category)).ThenBy(group => group[0].AtUtc).ToList();
		Drop(ranked.Skip(rules.Choices.DailyBudget).SelectMany(group => group), DropReason.DailyBudget, dropped);
		return [.. ranked.Take(rules.Choices.DailyBudget)];
	}

	/// <summary>
	/// Records every refused proposal that is not settled.
	/// </summary>
	/// <param name="refused">The refused proposals.</param>
	/// <param name="reason">Why.</param>
	/// <param name="dropped">Receives the proposals.</param>
	private static void Drop(IEnumerable<ReminderCandidate> refused, DropReason reason, List<DroppedReminder> dropped) =>
		dropped.AddRange(refused.Where(candidate => !candidate.IsSettled)
			.Select(candidate => new DroppedReminder(candidate.Category, candidate.SubjectId, candidate.AtUtc, reason)));

	/// <summary>
	/// Describes one notification.
	/// </summary>
	/// <param name="group">Its proposals in time order; the first one gives the identifier and the moment, also when settled.</param>
	/// <returns>The notification about the proposals that are not settled.</returns>
	private static ScheduledReminder Schedule(List<ReminderCandidate> group)
	{
		var first = group[0];
		return new ScheduledReminder(
			StableId(first.Category, first.SubjectId, first.AtUtc),
			first.Category,
			first.AtUtc,
			[.. group.Where(candidate => !candidate.IsSettled).Select(candidate => new ReminderItem(candidate.SubjectId, candidate.Code, candidate.Name, candidate.DurationMinutes))]);
	}
	#endregion
}
