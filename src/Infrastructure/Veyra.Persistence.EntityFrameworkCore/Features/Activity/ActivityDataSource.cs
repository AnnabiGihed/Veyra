namespace Veyra.Persistence.EntityFrameworkCore.Features.Activity;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the activity data of an account to its export, without internal keys.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class ActivityDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region Properties
	/// <inheritdoc />
	public string Section => "activity";
	#endregion

	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var plans = await dbContext.Set<ActivityPlan>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var sessions = await dbContext.Set<ActivitySession>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var pauses = await dbContext.Set<ActivityPause>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var steps = await dbContext.Set<DailySteps>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var routines = await dbContext.Set<GymRoutine>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new
		{
			Plans = plans.Select(row => row.ToSlot()),
			Reschedules = plans.Where(row => row.RescheduledTo is not null).Select(row => new { row.Kind, row.RescheduledFrom, row.RescheduledTo }),
			Sessions = sessions.OrderBy(row => row.StartedAtUtc).Select(row => new { row.Date, row.Kind, row.Minutes, row.StartedAtUtc, row.EstimatedKcal, row.Source, row.SourceId, row.Exercises }),
			Pauses = pauses.Select(row => new { row.Reason, row.From, row.To }),
			GymRoutines = routines.OrderBy(row => row.Name, StringComparer.Ordinal).Select(row => new { row.Name, row.Note, row.Exercises }),
			Steps = steps.OrderBy(row => row.Date).Select(row => new { row.Date, row.Steps, row.Source }),
		};
	}
	#endregion
}
