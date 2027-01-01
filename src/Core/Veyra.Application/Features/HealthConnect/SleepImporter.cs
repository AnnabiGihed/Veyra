namespace Veyra.Application.Features.HealthConnect;

using Veyra.Application.Features.Shared;
using Veyra.Application.Features.Sleep;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stages the imported nights that are new.
/// </summary>
/// <param name="deletedImports">Keeps deleted records from coming back.</param>
/// <param name="logs">The nights.</param>
/// <param name="calendar">The time zone.</param>
public sealed class SleepImporter(DeletedImports deletedImports, ISleepLogRepository logs, AccountCalendar calendar)
{
	#region Public Methods
	/// <summary>
	/// Stages the records.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="records">The records.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tally.</returns>
	public async Task<ImportTally> StageAsync(AccountId accountId, IReadOnlyList<ImportedSleep> records, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(records);
		var zone = await calendar.GetZoneAsync(accountId, cancellationToken).ConfigureAwait(false);
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var (imported, known, refused) = (0, 0, 0);
		foreach (var record in records)
		{
			var date = DateOnly.FromDateTime(LocalTimeResolver.ToLocal(record.WokeAtUtc, zone));
			var created = SleepLog.Create(accountId, new SleepEntry(date, record.BedAtUtc, record.WokeAtUtc, SleepSource.HealthConnect, record.SourceId, record.Quality));
			if (created.IsFailure || string.IsNullOrWhiteSpace(record.SourceId))
			{
				refused++;
			}
			else if (!seen.Add(record.SourceId)
				|| await deletedImports.ContainsAsync(accountId, ImportedRecordKind.Sleep, record.SourceId, cancellationToken).ConfigureAwait(false)
				|| await logs.FindBySourceAsync(accountId, record.SourceId, cancellationToken).ConfigureAwait(false) is not null)
			{
				known++;
			}
			else
			{
				logs.Add(created.Value);
				imported++;
			}
		}

		return new ImportTally(imported, known, refused);
	}
	#endregion
}
