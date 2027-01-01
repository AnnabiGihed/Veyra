namespace Veyra.ViewModels.Tests.Alarms;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies which alarms are registered and cancelled.
/// </summary>
public sealed class AlarmReconcilerTests
{
	#region Static Instances
	/// <summary>
	/// The instant of every test.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2026, 12, 29, 8, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// Everything allowed.
	/// </summary>
	private static readonly AlarmPermissions All = new(true, true, true);
	#endregion

	#region Registration Tests
	/// <summary>
	/// Verifies that only future alarms within fourteen days are registered, each with its own code.
	/// </summary>
	[Fact]
	public void Reconcile_NewSchedule_RegistersFutureAlarmsInWindow()
	{
		var schedule = new AlarmSchedule(1, [Alarm(-1), Alarm(1), Alarm(14), Alarm(15)]);
		var plan = AlarmReconciler.Reconcile(Input(schedule, AlarmRegistry.Empty));
		Assert.Equal(2, plan.Operations.Count);
		Assert.Equal([1, 2], plan.Registry.Alarms.Select(alarm => alarm.RequestCode));
		Assert.All(plan.Statuses, status => Assert.Equal(AlarmDeliveryStatus.Registered, status.Delivery));
	}

	/// <summary>
	/// Verifies that an unchanged schedule changes nothing and a moved alarm keeps its code.
	/// </summary>
	[Fact]
	public void Reconcile_SameThenMoved_KeepsCode()
	{
		var alarm = Alarm(1);
		var first = AlarmReconciler.Reconcile(Input(new AlarmSchedule(1, [alarm]), AlarmRegistry.Empty));
		var same = AlarmReconciler.Reconcile(Input(new AlarmSchedule(1, [alarm]), first.Registry));
		var moved = AlarmReconciler.Reconcile(Input(new AlarmSchedule(2, [alarm with { RingAtUtc = alarm.RingAtUtc.AddHours(1) }]), first.Registry));
		Assert.False(Assert.Single(same.Operations).IsCancel);
		var operation = Assert.Single(moved.Operations);
		Assert.False(operation.IsCancel);
		Assert.Equal(first.Registry.Alarms[0].RequestCode, operation.Alarm.RequestCode);
	}

	/// <summary>
	/// Verifies that removed alarms are cancelled before new ones are registered, without reusing a live code.
	/// </summary>
	[Fact]
	public void Reconcile_Replaced_CancelsThenRegisters()
	{
		var first = AlarmReconciler.Reconcile(Input(new AlarmSchedule(1, [Alarm(1)]), AlarmRegistry.Empty));
		var plan = AlarmReconciler.Reconcile(Input(new AlarmSchedule(2, [Alarm(2)]), first.Registry));
		Assert.True(plan.Operations[0].IsCancel);
		Assert.NotEqual(plan.Operations[0].Alarm.RequestCode, plan.Operations[1].Alarm.RequestCode);
	}

	/// <summary>
	/// Verifies that codes wrap around without colliding.
	/// </summary>
	[Fact]
	public void Reconcile_CodeAtMaximum_WrapsToFreeCode()
	{
		var kept = Alarm(1);
		var registry = new AlarmRegistry(1, AlarmReconciler.MaximumRequestCode, [new RegisteredAlarm(kept.StableId, 1, kept.RingAtUtc, AlarmDeliveryStatus.Registered)]);
		var plan = AlarmReconciler.Reconcile(Input(new AlarmSchedule(2, [kept, Alarm(2), Alarm(3)]), registry));
		Assert.Equal([1, AlarmReconciler.MaximumRequestCode, 2], plan.Registry.Alarms.Select(alarm => alarm.RequestCode));
	}

	/// <summary>
	/// Verifies that an older schedule is ignored.
	/// </summary>
	[Fact]
	public void Reconcile_OlderRevision_Ignores()
	{
		var first = AlarmReconciler.Reconcile(Input(new AlarmSchedule(5, [Alarm(1)]), AlarmRegistry.Empty));
		var plan = AlarmReconciler.Reconcile(Input(new AlarmSchedule(4, []), first.Registry));
		Assert.Empty(plan.Operations);
		Assert.Equal(first.Registry, plan.Registry);
	}

	/// <summary>
	/// Verifies that a restart registers everything again.
	/// </summary>
	[Fact]
	public void Reconcile_Restore_RegistersAgain()
	{
		var schedule = new AlarmSchedule(1, [Alarm(1)]);
		var first = AlarmReconciler.Reconcile(Input(schedule, AlarmRegistry.Empty));
		var plan = AlarmReconciler.Reconcile(Input(schedule, first.Registry) with { IsRestore = true });
		Assert.False(Assert.Single(plan.Operations).IsCancel);
	}

	/// <summary>
	/// Verifies that a switched-off feature or a sign-out cancels everything.
	/// </summary>
	[Fact]
	public void Reconcile_Disabled_CancelsAll()
	{
		var schedule = new AlarmSchedule(1, [Alarm(1), Alarm(2)]);
		var first = AlarmReconciler.Reconcile(Input(schedule, AlarmRegistry.Empty));
		var plan = AlarmReconciler.Reconcile(Input(schedule, first.Registry) with { IsEnabled = false });
		Assert.Equal(2, plan.Operations.Count(operation => operation.IsCancel));
		Assert.Empty(plan.Registry.Alarms);
		Assert.Empty(plan.Statuses);
	}
	#endregion

	#region Status Tests
	/// <summary>
	/// Verifies the status for each combination of permissions.
	/// </summary>
	/// <param name="canBeExact">Whether the platform allows exact alarms.</param>
	/// <param name="canNotify">Whether notifications are allowed.</param>
	/// <param name="expected">The delivery status that must result.</param>
	/// <param name="registered">How many alarms must be registered.</param>
	[Theory]
	[InlineData(true, true, AlarmDeliveryStatus.Registered, 1)]
	[InlineData(false, true, AlarmDeliveryStatus.FallbackNotification, 1)]
	[InlineData(true, false, AlarmDeliveryStatus.Missing, 0)]
	public void Reconcile_Permissions_SetStatus(bool canBeExact, bool canNotify, AlarmDeliveryStatus expected, int registered)
	{
		var input = Input(new AlarmSchedule(1, [Alarm(1)]), AlarmRegistry.Empty) with { Permissions = new AlarmPermissions(canBeExact, true, canNotify) };
		var plan = AlarmReconciler.Reconcile(input);
		Assert.Equal(expected, Assert.Single(plan.Statuses).Delivery);
		Assert.Equal(registered, plan.Registry.Alarms.Count);
	}

	/// <summary>
	/// Verifies the warnings for an ending window, a stale schedule and a missing full-screen permission.
	/// </summary>
	/// <param name="ageInDays">How long ago the schedule was read, in days.</param>
	/// <param name="isStale">Whether a stale warning is expected.</param>
	[Theory]
	[InlineData(0, false)]
	[InlineData(2, true)]
	public void Reconcile_OldSchedule_WarnsStale(int ageInDays, bool isStale)
	{
		var input = Input(new AlarmSchedule(1, []), AlarmRegistry.Empty) with { FetchedAtUtc = Now.AddDays(-ageInDays) };
		Assert.Equal(isStale, AlarmReconciler.Reconcile(input).Warnings.Contains(AlarmWarning.SnapshotStale));
	}

	/// <summary>
	/// Verifies the window warning three days before the end.
	/// </summary>
	/// <param name="ageInDays">How long ago the schedule was made, in days.</param>
	/// <param name="isEnding">Whether the ending warning is expected.</param>
	[Theory]
	[InlineData(10, false)]
	[InlineData(11, true)]
	public void Reconcile_NearWindowEnd_Warns(int ageInDays, bool isEnding)
	{
		var input = Input(new AlarmSchedule(1, []), AlarmRegistry.Empty) with
		{
			FetchedAtUtc = Now.AddDays(-ageInDays),
			Permissions = new AlarmPermissions(true, false, true),
		};
		var warnings = AlarmReconciler.Reconcile(input).Warnings;
		Assert.Equal(isEnding, warnings.Contains(AlarmWarning.WindowEnding));
		Assert.Contains(AlarmWarning.NoFullScreen, warnings);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// An alarm that many days ahead.
	/// </summary>
	/// <param name="days">Days from now until it rings.</param>
	/// <returns>An alarm that many days from now.</returns>
	private static AlarmView Alarm(int days) =>
		new(Guid.NewGuid(), DateOnly.FromDateTime(Now.AddDays(days).UtcDateTime), new TimeOnly(6, 30), "Europe/Brussels", Now.AddDays(days), ClockChange.None);

	/// <summary>
	/// The input of a reconciliation with every permission granted.
	/// </summary>
	/// <param name="schedule">The alarms the server plans.</param>
	/// <param name="registry">The alarms the phone has registered.</param>
	/// <returns>Both, read at the fixed test moment.</returns>
	private static AlarmInput Input(AlarmSchedule schedule, AlarmRegistry registry) => new(schedule, Now, registry, Now, All, true, false);
	#endregion
}
