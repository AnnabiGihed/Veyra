namespace Veyra.Jobs.Tests.Features.Hosting;

using Veyra.Jobs.Features.Hosting;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies when each job runs.
/// </summary>
public sealed class RecurringJobsTests
{
	#region Tests
	/// <summary>
	/// Every job is scheduled in Belgian time.
	/// </summary>
	[Fact]
	public void Register_AllJobs_UsesBrusselsTime()
	{
		var manager = new RecordingJobManager();

		RecurringJobs.Register(manager);

		Assert.Equal(4, manager.Schedules.Count);
		Assert.Equal(("*/5 * * * *", "Europe/Brussels"), manager.Schedules[RecurringJobs.PendingImportId]);
		Assert.Equal(("0 0,6,12,18 * * *", "Europe/Brussels"), manager.Schedules[RecurringJobs.SixHourlyImportId]);
		Assert.Equal(("30 4 * * *", "Europe/Brussels"), manager.Schedules[RecurringJobs.DailyImportId]);
		Assert.Equal(("30 3 * * *", "Europe/Brussels"), manager.Schedules[RecurringJobs.CleanupId]);
	}
	#endregion
}
