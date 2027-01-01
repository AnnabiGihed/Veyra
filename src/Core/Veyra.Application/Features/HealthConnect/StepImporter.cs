namespace Veyra.Application.Features.HealthConnect;

using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stages the imported step counts that are new or changed.
/// </summary>
/// <param name="activity">The counts.</param>
/// <param name="calendar">The local date.</param>
public sealed class StepImporter(IActivityRepository activity, AccountCalendar calendar)
{
	#region Public Methods
	/// <summary>
	/// Stages the records. The last record of a day wins.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="records">The records.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tally.</returns>
	public async Task<ImportTally> StageAsync(AccountId accountId, IReadOnlyList<ImportedSteps> records, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(records);
		var today = await calendar.TodayAsync(accountId, cancellationToken).ConfigureAwait(false);
		var tally = new ImportTally(0, 0, 0);
		foreach (var day in records.GroupBy(record => record.Date))
		{
			var stored = await activity.ListStepsAsync(accountId, day.Key, cancellationToken).ConfigureAwait(false);
			var count = stored.FirstOrDefault(candidate => candidate.Source == MeasurementSource.HealthConnect);
			tally = tally.Plus(new ImportTally(0, day.Count() - 1, 0)).Plus(StageDay(accountId, count, day.Last(), today));
		}

		return tally;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages the count of one day.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="count">The stored count, if any.</param>
	/// <param name="record">The record.</param>
	/// <param name="today">The current date.</param>
	/// <returns>The tally of the record.</returns>
	private ImportTally StageDay(AccountId accountId, DailySteps? count, ImportedSteps record, DateOnly today)
	{
		if (count is not null && string.Equals(count.SourceId, record.SourceId, StringComparison.Ordinal) && count.Steps == record.Steps)
		{
			return new ImportTally(0, 1, 0);
		}

		var target = count ?? DailySteps.Create(accountId, record.Date, MeasurementSource.HealthConnect);
		if (string.IsNullOrWhiteSpace(record.SourceId) || target.Record(record.Steps, record.SourceId, today).IsFailure)
		{
			return new ImportTally(0, 0, 1);
		}

		if (count is null)
		{
			activity.Add(target);
		}

		return new ImportTally(1, 0, 0);
	}
	#endregion
}
