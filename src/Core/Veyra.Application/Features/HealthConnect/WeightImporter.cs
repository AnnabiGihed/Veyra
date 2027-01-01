namespace Veyra.Application.Features.HealthConnect;

using Veyra.Application.Features.Health;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stages the imported weights that are new.
/// </summary>
/// <param name="weights">The weights.</param>
/// <param name="calendar">The local date.</param>
/// <param name="deletedImports">Keeps deleted records from coming back.</param>
/// <param name="review">Withdraws targets the imported weights rule out.</param>
public sealed class WeightImporter(IWeightRepository weights, AccountCalendar calendar, DeletedImports deletedImports, TargetEligibilityReview review)
{
	#region Public Methods
	/// <summary>
	/// Stages the records.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="records">The records.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tally.</returns>
	public async Task<ImportTally> StageAsync(AccountId accountId, IReadOnlyList<ImportedWeight> records, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(records);
		var today = await calendar.TodayAsync(accountId, cancellationToken).ConfigureAwait(false);
		var seen = new HashSet<string>(StringComparer.Ordinal);
		List<WeightEntry> added = [];
		var (known, refused) = (0, 0);
		foreach (var record in records)
		{
			var created = WeightEntry.Create(accountId, record.Date, record.WeightKg, MeasurementSource.HealthConnect, record.SourceId, today);
			if (created.IsFailure)
			{
				refused++;
			}
			else if (!seen.Add(record.SourceId)
				|| await deletedImports.ContainsAsync(accountId, ImportedRecordKind.Weight, record.SourceId, cancellationToken).ConfigureAwait(false)
				|| await weights.FindBySourceAsync(accountId, record.SourceId, cancellationToken).ConfigureAwait(false) is not null)
			{
				known++;
			}
			else
			{
				weights.Add(created.Value);
				added.Add(created.Value);
			}
		}

		if (added.Count > 0)
		{
			await review.ReviewAsync(accountId, new HealthChange(AddedWeights: added), cancellationToken).ConfigureAwait(false);
		}

		return new ImportTally(added.Count, known, refused);
	}
	#endregion
}
