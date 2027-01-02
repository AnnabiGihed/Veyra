namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores activity plans, sessions, pauses and steps; every read is limited to one account.
/// </summary>
public interface IActivityRepository
{
	#region Methods
	/// <summary>
	/// Lists the weekly slots.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The slots.</returns>
	Task<IReadOnlyList<ActivityPlan>> ListPlansAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Finds one slot.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The slot.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The slot, or null when it is not one of this account.</returns>
	Task<ActivityPlan?> FindPlanAsync(AccountId accountId, ActivityPlanId id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the sessions of a period.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="firstDate">The first date.</param>
	/// <param name="lastDate">The last date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The sessions in time order.</returns>
	Task<IReadOnlyList<ActivitySession>> ListSessionsAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken);

	/// <summary>
	/// Finds one session.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The session.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The session, or null when it is not one of this account.</returns>
	Task<ActivitySession?> FindSessionAsync(AccountId accountId, ActivitySessionId id, CancellationToken cancellationToken);

	/// <summary>
	/// Finds an imported session.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="sourceId">The identifier at the source.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The session, or null.</returns>
	Task<ActivitySession?> FindSessionBySourceAsync(AccountId accountId, string sourceId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the pauses.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked pauses.</returns>
	Task<IReadOnlyList<ActivityPause>> ListPausesAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the step counts of a day.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="day">The day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked counts, one per source.</returns>
	Task<IReadOnlyList<DailySteps>> ListStepsAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the gym routines.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The routines, the oldest first.</returns>
	Task<IReadOnlyList<GymRoutine>> ListRoutinesAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Finds one gym routine.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The routine.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked routine, or null when it is not one of this account.</returns>
	Task<GymRoutine?> FindRoutineAsync(AccountId accountId, GymRoutineId id, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a slot.
	/// </summary>
	/// <param name="plan">The slot.</param>
	void Add(ActivityPlan plan);

	/// <summary>
	/// Stages a session.
	/// </summary>
	/// <param name="session">The session.</param>
	void Add(ActivitySession session);

	/// <summary>
	/// Stages a pause.
	/// </summary>
	/// <param name="pause">The pause.</param>
	void Add(ActivityPause pause);

	/// <summary>
	/// Stages a step count.
	/// </summary>
	/// <param name="steps">The count.</param>
	void Add(DailySteps steps);

	/// <summary>
	/// Stages a gym routine.
	/// </summary>
	/// <param name="routine">The routine.</param>
	void Add(GymRoutine routine);

	/// <summary>
	/// Stages the removal of a slot.
	/// </summary>
	/// <param name="plan">The slot.</param>
	void Remove(ActivityPlan plan);

	/// <summary>
	/// Stages the removal of a session.
	/// </summary>
	/// <param name="session">The session.</param>
	void Remove(ActivitySession session);

	/// <summary>
	/// Stages the removal of a gym routine.
	/// </summary>
	/// <param name="routine">The routine.</param>
	void Remove(GymRoutine routine);
	#endregion
}
