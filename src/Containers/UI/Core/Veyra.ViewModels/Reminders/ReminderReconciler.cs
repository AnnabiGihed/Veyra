namespace Veyra.ViewModels.Reminders;

using System.Globalization;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides which reminder notifications to register and cancel.
/// </summary>
public static class ReminderReconciler
{
	#region Constants
	/// <summary>
	/// The first reminder request code; alarms stay below it.
	/// </summary>
	public const int FirstRequestCode = 1_000_000;
	#endregion

	#region Static Instances
	/// <summary>
	/// How long a reminder that Android may deliver late is left registered.
	/// </summary>
	public static readonly TimeSpan LateLimit = TimeSpan.FromMinutes(30);
	#endregion

	#region Public Methods
	/// <summary>
	/// Compares the server's reminders with the registrations. Reminders of an unknown category are not scheduled.
	/// </summary>
	/// <param name="reminders">The reminders to have.</param>
	/// <param name="registry">What is registered.</param>
	/// <param name="now">The current instant; past reminders are never scheduled.</param>
	/// <param name="isRestore">True to register everything again.</param>
	/// <param name="language">The language of the texts, so that a change of language schedules them again.</param>
	/// <returns>The changes and the new registry.</returns>
	public static ReminderPlan Reconcile(
		IReadOnlyList<ScheduledReminder> reminders,
		ReminderRegistry registry,
		DateTimeOffset now,
		bool isRestore,
		string language = "")
	{
		ArgumentNullException.ThrowIfNull(reminders);
		ArgumentNullException.ThrowIfNull(registry);
		var due = reminders.Where(reminder => reminder.AtUtc > now && Enum.IsDefined(reminder.Category)).DistinctBy(reminder => reminder.Id).ToList();
		var wanted = Assign(due, registry, language);
		var listed = due.Select(reminder => reminder.Id).ToHashSet();
		var late = registry.Reminders
			.Where(entry => !entry.IsCancelling && entry.AtUtc <= now && now - entry.AtUtc <= LateLimit && !listed.Contains(entry.Id))
			.ToList();
		var staying = wanted.Select(pair => pair.Entry).Concat(late).Select(entry => entry.RequestCode).ToHashSet();
		var operations = registry.Reminders
			.Where(entry => !staying.Contains(entry.RequestCode))
			.Select(entry => new ReminderOperation(entry, null))
			.ToList();
		operations.AddRange(wanted
			.Where(pair => isRestore || !pair.Entry.IsAccepted)
			.Select(pair => new ReminderOperation(pair.Entry, pair.Reminder)));
		var next = wanted.Select(pair => pair.Entry.RequestCode + 1).Append(registry.NextRequestCode).Max();
		return new ReminderPlan(operations, new ReminderRegistry(next, [.. wanted.Select(pair => pair.Entry with { IsAccepted = true }), .. late]));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives every wanted reminder its request code and remembers what Android already accepted.
	/// </summary>
	/// <param name="due">The future reminders.</param>
	/// <param name="registry">What is registered.</param>
	/// <param name="language">The language of the texts.</param>
	/// <returns>The entries with their reminders.</returns>
	private static List<(RegisteredReminder Entry, ScheduledReminder Reminder)> Assign(
		List<ScheduledReminder> due,
		ReminderRegistry registry,
		string language)
	{
		var known = registry.Reminders.Where(entry => !entry.IsCancelling).DistinctBy(entry => entry.Id).ToDictionary(entry => entry.Id);
		var used = registry.Reminders.Select(entry => entry.RequestCode).ToHashSet();
		var next = registry.NextRequestCode;
		var wanted = new List<(RegisteredReminder, ScheduledReminder)>();
		foreach (var reminder in due)
		{
			var old = known.GetValueOrDefault(reminder.Id);
			while (old is null && used.Contains(next))
			{
				next++;
			}

			var code = old?.RequestCode ?? next++;
			used.Add(code);
			var content = Fingerprint(reminder, language);
			var isAccepted = old is { IsAccepted: true } && old.AtUtc == reminder.AtUtc && string.Equals(old.Content, content, StringComparison.Ordinal);
			wanted.Add((new RegisteredReminder(reminder.Id, code, reminder.AtUtc) { Content = content, IsAccepted = isAccepted }, reminder));
		}

		return wanted;
	}

	/// <summary>
	/// Describes everything the notification text depends on.
	/// </summary>
	/// <param name="reminder">The reminder as the server plans it.</param>
	/// <param name="language">The language of the notification text.</param>
	/// <returns>A value that changes when the reminder must be scheduled again.</returns>
	private static string Fingerprint(ScheduledReminder reminder, string language) => string.Join(
		'|',
		reminder.Items
			.Select(item => string.Create(CultureInfo.InvariantCulture, $"{item.Code}:{item.Name}:{item.DurationMinutes}"))
			.Prepend(reminder.Category.ToString())
			.Prepend(language));
	#endregion
}
