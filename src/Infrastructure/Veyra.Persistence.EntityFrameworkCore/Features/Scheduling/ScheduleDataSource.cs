namespace Veyra.Persistence.EntityFrameworkCore.Features.Scheduling;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Scheduling;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports the overrides, proposals and plan revisions with their alarms and check-offs.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class ScheduleDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region Properties
	/// <inheritdoc />
	public string Section => "schedule";
	#endregion

	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var overrides = await dbContext.Set<DayOverride>().AsNoTracking()
			.Where(change => change.AccountId == accountId)
			.OrderBy(change => change.Date)
			.Select(change => new { change.Date, change.Kind, change.StartTime, change.ExtraCommuteMinutes })
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var proposals = await dbContext.Set<ScheduleProposal>().AsNoTracking()
			.Where(proposal => proposal.AccountId == accountId)
			.OrderBy(proposal => proposal.CreatedAtUtc)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var plans = await dbContext.Set<SchedulePlan>().AsNoTracking()
			.Where(plan => plan.AccountId == accountId)
			.OrderBy(plan => plan.Revision)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new
		{
			overrides,
			proposals = proposals.Select(proposal => new { proposal.CreatedAtUtc, proposal.Status, proposal.ZoneId, proposal.Days }).ToList(),
			plans = plans.Select(Describe).ToList(),
		};
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Describes a revision without internal keys.
	/// </summary>
	/// <param name="plan">The revision.</param>
	/// <returns>The description.</returns>
	private static object Describe(SchedulePlan plan) => new
	{
		plan.Revision,
		plan.ConfirmedAtUtc,
		plan.IsActive,
		plan.Days,
		Alarms = plan.Alarms.Select(alarm => new { alarm.Date, alarm.WakeLocal, alarm.ZoneId, alarm.RingAtUtc }).ToList(),
		Tasks = plan.Occurrences.Select(task => new { task.Date, task.Name, task.StartAtUtc, task.CompletedAtUtc }).ToList(),
	};
	#endregion
}
