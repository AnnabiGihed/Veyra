namespace Veyra.Application.Features.HealthConnect;

using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stages the imported activities that are new.
/// </summary>
/// <param name="deletedImports">Keeps deleted records from coming back.</param>
/// <param name="activity">The sessions.</param>
/// <param name="estimator">The energy estimate.</param>
/// <param name="calendar">The time zone.</param>
/// <param name="clock">The clock.</param>
public sealed class ActivityImporter(DeletedImports deletedImports, IActivityRepository activity, ActivityEstimator estimator, AccountCalendar calendar, TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Stages the records.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="records">The records.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tally.</returns>
	public async Task<ImportTally> StageAsync(AccountId accountId, IReadOnlyList<ImportedActivity> records, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(records);
		var zone = await calendar.GetZoneAsync(accountId, cancellationToken).ConfigureAwait(false);
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var (imported, known, refused) = (0, 0, 0);
		foreach (var record in records)
		{
			var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(record.StartedAtUtc, zone).DateTime);
			var entry = new SessionEntry(date, record.Kind, record.Minutes, record.StartedAtUtc, MeasurementSource.HealthConnect, record.SourceId, null);
			var estimate = await estimator.EstimateAsync(accountId, record.Kind, record.Minutes, cancellationToken).ConfigureAwait(false);
			var created = ActivitySession.Create(accountId, entry, estimate, clock.GetUtcNow());
			if (created.IsFailure || !Enum.IsDefined(record.Kind))
			{
				refused++;
			}
			else if (!seen.Add(record.SourceId)
				|| await deletedImports.ContainsAsync(accountId, ImportedRecordKind.Workout, record.SourceId, cancellationToken).ConfigureAwait(false)
				|| await activity.FindSessionBySourceAsync(accountId, record.SourceId, cancellationToken).ConfigureAwait(false) is not null)
			{
				known++;
			}
			else
			{
				activity.Add(created.Value);
				imported++;
			}
		}

		return new ImportTally(imported, known, refused);
	}
	#endregion
}
