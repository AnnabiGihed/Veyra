namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records nights by hand and compares a week with the one before it.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class SleepLogViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The days of nights listed.
	/// </summary>
	private const int HistoryDays = 14;
	#endregion

	#region Fields
	/// <summary>
	/// The home zone of the account.
	/// </summary>
	private TimeZoneInfo zone = TimeZoneInfo.Utc;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the recorded nights, newest first.
	/// </summary>
	public IReadOnlyList<SleepLogView> Logs { get; private set; } = [];

	/// <summary>
	/// Gets the comparison of this week with the one before.
	/// </summary>
	public SleepWeek? Week { get; private set; }

	/// <summary>
	/// Gets or sets the morning the person woke up.
	/// </summary>
	public DateOnly WakeDate { get; set; }

	/// <summary>
	/// Gets or sets the time the person went to bed.
	/// </summary>
	public TimeOnly? BedTime { get; set; }

	/// <summary>
	/// Gets or sets the time the person woke up.
	/// </summary>
	public TimeOnly? WakeTime { get; set; }

	/// <summary>
	/// Gets or sets how well the person slept, from one to five.
	/// </summary>
	public int? Quality { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Records the night in the form.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task AddAsync(CancellationToken cancellationToken)
	{
		if (BedTime is not { } bedTime || WakeTime is not { } wakeTime)
		{
			SayFillIn();
			return;
		}

		// A bedtime later on the clock than the wake time belongs to the evening before.
		var bedDate = bedTime >= wakeTime ? WakeDate.AddDays(-1) : WakeDate;
		var bed = ToUtc(bedDate, bedTime);
		var woke = ToUtc(WakeDate, wakeTime);
		var now = Services.Clock.GetUtcNow();
		if (woke > now)
		{
			Say("SleepLog.Future", isProblem: true);
			return;
		}

		var request = new LogSleepRequest(bed, woke, SleepSource.Manual, null, Quality, Guid.CreateVersion7(), now);
		await ApplyAsync(Endpoints.LogSleep(request), cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Removes a night.
	/// </summary>
	/// <param name="id">The log.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public Task RemoveAsync(Guid id, CancellationToken cancellationToken) =>
		ApplyAsync(Endpoints.DeleteSleepLog(id), cancellationToken);
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Logs.Count > 0;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		zone = await HomeZoneAsync(cancellationToken).ConfigureAwait(false);
		var today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		if (WakeDate == default)
		{
			WakeDate = today;
		}

		var logs = await ReadAsync(Endpoints.SleepLogs(today.AddDays(-HistoryDays), today), cancellationToken).ConfigureAwait(false) ?? [];
		Logs = logs.OrderByDescending(log => log.WokeAtUtc).ToList();
		if (State is not (ScreenState.FeatureOff or ScreenState.Failed))
		{
			var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
			Week = await ReadAsync(Endpoints.SleepWeek(monday), cancellationToken).ConfigureAwait(false);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Turns a local date and time of the home zone into a moment.
	/// </summary>
	/// <param name="date">The calendar date in the home time zone.</param>
	/// <param name="time">The wall clock time in the home time zone.</param>
	/// <returns>The moment; a time that the clock change skips moves one hour later.</returns>
	private DateTimeOffset ToUtc(DateOnly date, TimeOnly time)
	{
		var local = date.ToDateTime(time);
		if (zone.IsInvalidTime(local))
		{
			local = local.AddHours(1);
		}

		return new DateTimeOffset(local, zone.GetUtcOffset(local)).ToUniversalTime();
	}
	#endregion
}
