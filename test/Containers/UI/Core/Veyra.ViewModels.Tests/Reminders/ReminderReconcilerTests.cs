namespace Veyra.ViewModels.Tests.Reminders;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies which reminder notifications are scheduled and cancelled.
/// </summary>
public sealed class ReminderReconcilerTests
{
	#region Static Instances
	/// <summary>
	/// The instant of every test.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2026, 12, 29, 8, 0, 0, TimeSpan.Zero);
	#endregion

	#region Reconciliation Tests
	/// <summary>
	/// Verifies that past reminders are skipped and codes start above the alarm range.
	/// </summary>
	[Fact]
	public void Reconcile_New_SchedulesFutureOnly()
	{
		var plan = ReminderReconciler.Reconcile([Reminder(-1), Reminder(1), Reminder(2)], ReminderRegistry.Empty, Now, isRestore: false);
		Assert.Equal([ReminderReconciler.FirstRequestCode, ReminderReconciler.FirstRequestCode + 1], plan.Registry.Reminders.Select(entry => entry.RequestCode));
	}

	/// <summary>
	/// Verifies that an unchanged reminder is left alone and a vanished one cancelled.
	/// </summary>
	[Fact]
	public void Reconcile_Changed_CancelsOnlyVanished()
	{
		var stays = Reminder(1);
		var first = ReminderReconciler.Reconcile([stays, Reminder(2)], ReminderRegistry.Empty, Now, isRestore: false);
		var plan = ReminderReconciler.Reconcile([stays], first.Registry, Now, isRestore: false);
		Assert.Null(Assert.Single(plan.Operations).Details);
	}

	/// <summary>
	/// Verifies that a restart schedules everything again with the same codes.
	/// </summary>
	[Fact]
	public void Reconcile_Restore_SchedulesAgain()
	{
		var reminders = new[] { Reminder(1) };
		var first = ReminderReconciler.Reconcile(reminders, ReminderRegistry.Empty, Now, isRestore: false);
		var plan = ReminderReconciler.Reconcile(reminders, first.Registry, Now, isRestore: true);
		Assert.Equal(first.Registry.Reminders[0], Assert.Single(plan.Operations).Entry);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// A water reminder that many hours ahead.
	/// </summary>
	/// <param name="hours">Hours from now until it is due.</param>
	/// <returns>A water reminder that many hours from now.</returns>
	private static ScheduledReminder Reminder(int hours) => new(Guid.NewGuid(), ReminderCategory.Water, Now.AddHours(hours), []);
	#endregion
}
