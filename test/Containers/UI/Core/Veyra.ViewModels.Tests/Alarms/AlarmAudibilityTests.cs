namespace Veyra.ViewModels.Tests.Alarms;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the warnings about alarms that would not wake the person.
/// </summary>
public sealed class AlarmAudibilityTests
{
	#region Warning Tests
	/// <summary>
	/// Verifies that a silent phone is reported before the night.
	/// </summary>
	[Fact]
	public void Reconcile_UpcomingAlarmThatCannotBeHeard_Warns()
	{
		var warnings = Warnings(new AlarmPermissions(true, true, true) { IsSilenced = true });
		Assert.Contains(AlarmWarning.SoundOff, warnings);
		Assert.DoesNotContain(AlarmWarning.ExactAlarmsOff, warnings);
	}

	/// <summary>
	/// Verifies that the missing exact alarm permission is reported.
	/// </summary>
	[Fact]
	public void Reconcile_ExactAlarmsNotAllowed_Warns()
	{
		Assert.Contains(AlarmWarning.ExactAlarmsOff, Warnings(new AlarmPermissions(false, true, true)));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reconciles one upcoming alarm.
	/// </summary>
	/// <param name="permissions">What the phone allows.</param>
	/// <returns>The warnings.</returns>
	private static IReadOnlyList<AlarmWarning> Warnings(AlarmPermissions permissions)
	{
		var now = new DateTimeOffset(2026, 12, 29, 20, 0, 0, TimeSpan.Zero);
		var alarm = new AlarmView(Guid.NewGuid(), new DateOnly(2026, 12, 30), new TimeOnly(7, 0), "Europe/Brussels", now.AddHours(10), ClockChange.None);
		var input = new AlarmInput(new AlarmSchedule(1, [alarm]), now, AlarmRegistry.Empty, now, permissions, true, false);
		return AlarmReconciler.Reconcile(input).Warnings;
	}
	#endregion
}
