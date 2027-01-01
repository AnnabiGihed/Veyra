namespace Veyra.ViewModels.Alarms;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides which alarms to register and cancel so that the phone matches the approved schedule.
/// </summary>
public static class AlarmReconciler
{
	#region Constants
	/// <summary>
	/// Request codes run from one to this; small enough to cancel the whole range when the registry is lost.
	/// </summary>
	public const int MaximumRequestCode = 999;
	#endregion

	#region Static Instances
	/// <summary>
	/// How late an undelivered alarm may still ring.
	/// </summary>
	public static readonly TimeSpan LateLimit = TimeSpan.FromMinutes(30);

	/// <summary>
	/// How long an alarm counts as ringing when its dismissal was never recorded.
	/// </summary>
	private static readonly TimeSpan RingingLimit = TimeSpan.FromHours(3);

	/// <summary>
	/// How far ahead alarms are registered.
	/// </summary>
	private static readonly TimeSpan Window = TimeSpan.FromDays(14);

	/// <summary>
	/// How close to the end of the window the person is warned.
	/// </summary>
	private static readonly TimeSpan WindowWarning = TimeSpan.FromDays(3);

	/// <summary>
	/// The age from which a schedule counts as stale.
	/// </summary>
	private static readonly TimeSpan StaleAfter = TimeSpan.FromDays(2);
	#endregion

	#region Public Methods
	/// <summary>
	/// Compares the schedule with the registrations. Every wanted alarm is registered again, because Android may have dropped
	/// it.
	/// </summary>
	/// <param name="input">The situation.</param>
	/// <returns>The changes, the new registry and what to show.</returns>
	public static AlarmPlan Reconcile(AlarmInput input)
	{
		ArgumentNullException.ThrowIfNull(input);
		if (!input.IsEnabled || input.Snapshot is not { } snapshot || IsNoPlan(snapshot))
		{
			var cancels = input.Registry.Alarms.Select(alarm => new AlarmOperation(alarm, null)).ToList();
			return new AlarmPlan(cancels, AlarmRegistry.Empty with { NextRequestCode = input.Registry.NextRequestCode }, [], []);
		}

		if (snapshot.Revision < input.Registry.Revision && !input.IsRestore)
		{
			return new AlarmPlan([], input.Registry, [], []);
		}

		return Apply(input, snapshot);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Revision zero without alarms is the answer for an account without a plan.
	/// </summary>
	/// <param name="snapshot">The schedule.</param>
	/// <returns>Whether the plan was withdrawn.</returns>
	private static bool IsNoPlan(AlarmSchedule snapshot) => snapshot.Revision == 0 && snapshot.Alarms.Count == 0;

	/// <summary>
	/// Builds the changes for a schedule that is in force.
	/// </summary>
	/// <param name="input">The situation.</param>
	/// <param name="snapshot">The schedule.</param>
	/// <returns>What to register, cancel and report so that the phone matches the schedule.</returns>
	private static AlarmPlan Apply(AlarmInput input, AlarmSchedule snapshot)
	{
		var delivery = DeliveryFor(input.Permissions);
		var due = snapshot.Alarms
			.Where(alarm => alarm.RingAtUtc > input.NowUtc && alarm.RingAtUtc <= input.NowUtc + Window)
			.DistinctBy(alarm => alarm.StableId)
			.OrderBy(alarm => alarm.RingAtUtc)
			.ToList();
		var moved = due.Select(alarm => alarm.StableId).ToHashSet();
		var held = input.Registry.Alarms.Where(alarm => IsHeld(alarm, moved, input.NowUtc)).ToList();
		var wanted = delivery == AlarmDeliveryStatus.Missing ? [] : Assign(due, input.Registry);
		var staying = wanted.Concat(held).Select(alarm => alarm.RequestCode).ToHashSet();
		var operations = input.Registry.Alarms
			.Where(alarm => !staying.Contains(alarm.RequestCode))
			.Select(alarm => new AlarmOperation(alarm, null))
			.ToList();
		if (delivery != AlarmDeliveryStatus.Missing)
		{
			operations.AddRange(wanted.Concat(held.Where(alarm => MustSound(alarm, input))).Select(alarm => new AlarmOperation(alarm, delivery)));
		}

		var next = wanted.Select(alarm => alarm.RequestCode + 1).Append(input.Registry.NextRequestCode).Max();
		var registry = new AlarmRegistry(snapshot.Revision, next > MaximumRequestCode ? 1 : next, [.. wanted, .. held]);
		var statuses = due.Select(alarm => new AlarmStatus(alarm, delivery)).ToList();
		return new AlarmPlan(operations, registry, statuses, Warnings(input, due))
		{
			Missed = input.Registry.Alarms.Where(alarm => IsMissed(alarm, moved, input.NowUtc)).Select(ToMissed).ToList(),
		};
	}

	/// <summary>
	/// A synchronization never removes an alarm that rings, is snoozed or is late without having been delivered.
	/// </summary>
	/// <param name="alarm">The registered alarm.</param>
	/// <param name="moved">The occurrences the schedule places in the future.</param>
	/// <param name="now">The current instant.</param>
	/// <returns>Whether it stays registered although the schedule does not ask for it.</returns>
	private static bool IsHeld(RegisteredAlarm alarm, HashSet<Guid> moved, DateTimeOffset now) => alarm.Phase switch
	{
		AlarmPhase.Scheduled => alarm.RingAtUtc <= now && now - alarm.RingAtUtc <= LateLimit && !moved.Contains(alarm.StableId),
		AlarmPhase.Ringing => now - alarm.DueAtUtc <= RingingLimit,
		AlarmPhase.Snoozed => now - alarm.DueAtUtc <= LateLimit,
		_ => false,
	};

	/// <summary>
	/// A ringing alarm is only started again after a restart, which silenced it.
	/// </summary>
	/// <param name="alarm">An alarm that stays registered.</param>
	/// <param name="input">The situation.</param>
	/// <returns>Whether it must be registered again.</returns>
	private static bool MustSound(RegisteredAlarm alarm, AlarmInput input) =>
		alarm.Phase != AlarmPhase.Ringing || (input.IsRestore && input.NowUtc - alarm.DueAtUtc <= LateLimit);

	/// <summary>
	/// Tells whether an alarm was due too long ago to ring now and was never delivered.
	/// </summary>
	/// <param name="alarm">The registered alarm.</param>
	/// <param name="moved">The occurrences the schedule places in the future.</param>
	/// <param name="now">The current instant.</param>
	/// <returns>Whether it was missed.</returns>
	private static bool IsMissed(RegisteredAlarm alarm, HashSet<Guid> moved, DateTimeOffset now) =>
		alarm.Phase switch
		{
			AlarmPhase.Scheduled => now - alarm.DueAtUtc > LateLimit && !moved.Contains(alarm.StableId),
			AlarmPhase.Snoozed => now - alarm.DueAtUtc > LateLimit,

			// Nothing sounds that long: whatever rang is gone and nobody ended the alarm.
			AlarmPhase.Ringing => now - alarm.DueAtUtc > RingingLimit,
			_ => false,
		};

	/// <summary>
	/// Describes a registration as a missed alarm.
	/// </summary>
	/// <param name="alarm">The registration.</param>
	/// <returns>The record that keeps an overdue alarm until the person has seen it.</returns>
	private static MissedAlarm ToMissed(RegisteredAlarm alarm) => new(alarm.StableId, alarm.DueAtUtc, alarm.WakeLocal, alarm.ZoneId, false);

	/// <summary>
	/// Builds the entries of the future alarms; an alarm that rings or is snoozed keeps its own code.
	/// </summary>
	/// <param name="due">The future alarms.</param>
	/// <param name="registry">What is registered.</param>
	/// <returns>The entries, with the delivery Android already accepted for the same instant.</returns>
	private static List<RegisteredAlarm> Assign(List<AlarmView> due, AlarmRegistry registry)
	{
		var known = registry.Alarms
			.Where(alarm => alarm.Phase == AlarmPhase.Scheduled)
			.DistinctBy(alarm => alarm.StableId)
			.ToDictionary(alarm => alarm.StableId);
		var used = registry.Alarms.Select(alarm => alarm.RequestCode).ToHashSet();
		var code = registry.NextRequestCode;
		var result = new List<RegisteredAlarm>();
		foreach (var alarm in due)
		{
			var old = known.GetValueOrDefault(alarm.StableId);
			var accepted = old?.RingAtUtc == alarm.RingAtUtc ? old.Delivery : AlarmDeliveryStatus.Missing;
			var requestCode = old?.RequestCode ?? TakeCode(used, ref code);
			result.Add(new RegisteredAlarm(alarm.StableId, requestCode, alarm.RingAtUtc, accepted)
			{
				WakeLocal = alarm.WakeLocal,
				ZoneId = alarm.ZoneId,
			});
		}

		return result;
	}

	/// <summary>
	/// Takes the next free request code.
	/// </summary>
	/// <param name="used">The codes in use.</param>
	/// <param name="candidate">Where to start looking.</param>
	/// <returns>The free code.</returns>
	private static int TakeCode(HashSet<int> used, ref int candidate)
	{
		while (candidate > MaximumRequestCode || !used.Add(candidate))
		{
			candidate = candidate >= MaximumRequestCode ? 1 : candidate + 1;
		}

		return candidate;
	}

	/// <summary>
	/// Maps what Android allows to how an alarm can reach the person.
	/// </summary>
	/// <param name="permissions">What Android allows.</param>
	/// <returns>How a registered alarm can ring with the permissions granted: exactly, late or not audibly.</returns>
	private static AlarmDeliveryStatus DeliveryFor(AlarmPermissions permissions)
	{
		if (!permissions.CanPostNotifications)
		{
			// Without notifications an alarm cannot show anything to dismiss it with.
			return AlarmDeliveryStatus.Missing;
		}

		return permissions.CanScheduleExactAlarms ? AlarmDeliveryStatus.Registered : AlarmDeliveryStatus.FallbackNotification;
	}

	/// <summary>
	/// Collects the reasons why the registrations may not be enough.
	/// </summary>
	/// <param name="input">The situation.</param>
	/// <param name="due">The future alarms.</param>
	/// <returns>The problems to tell the person about, such as a missing permission or no alarm in the coming days.</returns>
	private static List<AlarmWarning> Warnings(AlarmInput input, List<AlarmView> due)
	{
		var warnings = new List<AlarmWarning>();
		if (input.FetchedAtUtc is { } fetched)
		{
			if (fetched + Window - input.NowUtc <= WindowWarning)
			{
				warnings.Add(AlarmWarning.WindowEnding);
			}

			if (input.NowUtc - fetched >= StaleAfter)
			{
				warnings.Add(AlarmWarning.SnapshotStale);
			}
		}

		if (!input.Permissions.CanUseFullScreenIntent)
		{
			warnings.Add(AlarmWarning.NoFullScreen);
		}

		if (due.Count > 0 && !input.Permissions.CanScheduleExactAlarms)
		{
			warnings.Add(AlarmWarning.ExactAlarmsOff);
		}

		if (due.Count > 0 && input.Permissions.IsSilenced)
		{
			warnings.Add(AlarmWarning.SoundOff);
		}

		// The approved instant is still registered; only the explanation of the clock change is unknown.
		if (due.Exists(alarm => !Enum.IsDefined(alarm.ClockChange)))
		{
			warnings.Add(AlarmWarning.UpdateRequired);
		}

		return warnings;
	}
	#endregion
}
