namespace Veyra.Persistence.EntityFrameworkCore.Features.Activity;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Activity;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Implements <see cref="IActivityRepository"/> on the database.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class ActivityRepository(VeyraDbContext dbContext) : IActivityRepository
{
	#region IActivityRepository Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyList<ActivityPlan>> ListPlansAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await dbContext.Set<ActivityPlan>()
			.Where(row => row.AccountId == accountId)
			.OrderBy(row => row.Weekday).ThenBy(row => row.Time).ThenBy(row => row.Id)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<ActivityPlan?> FindPlanAsync(AccountId accountId, ActivityPlanId id, CancellationToken cancellationToken) =>
		dbContext.Set<ActivityPlan>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<ActivitySession>> ListSessionsAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken) =>
		await dbContext.Set<ActivitySession>().AsNoTracking()
			.Where(row => row.AccountId == accountId && row.Date >= firstDate && row.Date <= lastDate)
			.OrderBy(row => row.StartedAtUtc)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<ActivitySession?> FindSessionAsync(AccountId accountId, ActivitySessionId id, CancellationToken cancellationToken) =>
		dbContext.Set<ActivitySession>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.Id == id, cancellationToken);

	/// <inheritdoc />
	public Task<ActivitySession?> FindSessionBySourceAsync(AccountId accountId, string sourceId, CancellationToken cancellationToken) =>
		dbContext.Set<ActivitySession>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.SourceId == sourceId, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<ActivityPause>> ListPausesAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await dbContext.Set<ActivityPause>()
			.Where(row => row.AccountId == accountId)
			.OrderBy(row => row.From)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public async Task<IReadOnlyList<DailySteps>> ListStepsAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken) =>
		await dbContext.Set<DailySteps>()
			.Where(row => row.AccountId == accountId && row.Date == day)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public async Task<IReadOnlyList<GymRoutine>> ListRoutinesAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await dbContext.Set<GymRoutine>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.OrderBy(row => row.Id)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<GymRoutine?> FindRoutineAsync(AccountId accountId, GymRoutineId id, CancellationToken cancellationToken) =>
		dbContext.Set<GymRoutine>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.Id == id, cancellationToken);

	/// <inheritdoc />
	public void Add(ActivityPlan plan) =>
		dbContext.Add(plan);

	/// <inheritdoc />
	public void Add(ActivitySession session) =>
		dbContext.Add(session);

	/// <inheritdoc />
	public void Add(ActivityPause pause) =>
		dbContext.Add(pause);

	/// <inheritdoc />
	public void Add(DailySteps steps) =>
		dbContext.Add(steps);

	/// <inheritdoc />
	public void Add(GymRoutine routine) =>
		dbContext.Add(routine);

	/// <inheritdoc />
	public void Remove(ActivityPlan plan) =>
		dbContext.Remove(plan);

	/// <inheritdoc />
	public void Remove(ActivitySession session) =>
		dbContext.Remove(session);

	/// <inheritdoc />
	public void Remove(GymRoutine routine) =>
		dbContext.Remove(routine);
	#endregion
}
