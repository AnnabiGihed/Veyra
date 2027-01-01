namespace Veyra.Jobs.Features.Hosting;

using Hangfire;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Jobs.Features.Operations;
using Veyra.Jobs.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Declares when each job runs, in Belgian time.
/// </summary>
public static class RecurringJobs
{
	#region Constants
	/// <summary>
	/// The import of feeds that change during the day.
	/// </summary>
	public const string SixHourlyImportId = "price-imports-six-hourly";

	/// <summary>
	/// The import of daily files.
	/// </summary>
	public const string DailyImportId = "price-imports-daily";

	/// <summary>
	/// The removal of records past their retention.
	/// </summary>
	public const string CleanupId = "retention-cleanup";

	/// <summary>
	/// The imports the back office asked for.
	/// </summary>
	public const string PendingImportId = "price-imports-requested";

	/// <summary>
	/// Every five minutes.
	/// </summary>
	public const string PendingCron = "*/5 * * * *";

	/// <summary>
	/// Midnight, 06:00, noon and 18:00.
	/// </summary>
	public const string SixHourlyCron = "0 0,6,12,18 * * *";

	/// <summary>
	/// 04:30, after the daily files are published.
	/// </summary>
	public const string DailyCron = "30 4 * * *";

	/// <summary>
	/// 03:30, when little else runs.
	/// </summary>
	public const string CleanupCron = "30 3 * * *";

	/// <summary>
	/// The zone of the schedules.
	/// </summary>
	public const string TimeZoneId = "Europe/Brussels";
	#endregion

	#region Public Methods
	/// <summary>
	/// Adds or updates every schedule.
	/// </summary>
	/// <param name="manager">The schedules.</param>
	public static void Register(IRecurringJobManager manager)
	{
		ArgumentNullException.ThrowIfNull(manager);
		var options = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId) };
		manager.AddOrUpdate<PriceImportJob>(
			SixHourlyImportId,
			job => job.RunAsync(SourceCadence.SixHourly, CancellationToken.None),
			SixHourlyCron,
			options);
		manager.AddOrUpdate<PriceImportJob>(
			DailyImportId,
			job => job.RunAsync(SourceCadence.Daily, CancellationToken.None),
			DailyCron,
			options);
		manager.AddOrUpdate<PendingImportJob>(PendingImportId, job => job.RunAsync(CancellationToken.None), PendingCron, options);
		manager.AddOrUpdate<RetentionCleanupJob>(CleanupId, job => job.RunAsync(CancellationToken.None), CleanupCron, options);
	}
	#endregion
}
