namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the profile, goal and check-in of one account.
/// </summary>
public interface IHealthProfileRepository
{
	#region Methods
	/// <summary>
	/// Finds the profile.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The profile, or null.</returns>
	Task<HealthProfile?> FindProfileAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the weight goal.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The goal, or null.</returns>
	Task<WeightGoal?> FindGoalAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the check-in with its answers.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The check-in, or null.</returns>
	Task<HealthCheckIn?> FindCheckInAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new profile.
	/// </summary>
	/// <param name="profile">The profile.</param>
	void Add(HealthProfile profile);

	/// <summary>
	/// Stages a new goal.
	/// </summary>
	/// <param name="goal">The goal.</param>
	void Add(WeightGoal goal);

	/// <summary>
	/// Stages a new check-in.
	/// </summary>
	/// <param name="checkIn">The check-in.</param>
	void Add(HealthCheckIn checkIn);

	/// <summary>
	/// Stages the removal of a goal.
	/// </summary>
	/// <param name="goal">The goal.</param>
	void Remove(WeightGoal goal);
	#endregion
}
