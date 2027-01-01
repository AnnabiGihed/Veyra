namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores nutrition targets; every read is limited to one account.
/// </summary>
public interface INutritionTargetRepository
{
	#region Methods
	/// <summary>
	/// Finds one target.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The target.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The target, or null when it is not one of this account.</returns>
	Task<NutritionTarget?> FindAsync(AccountId accountId, NutritionTargetId id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the targets in a state.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="status">The state.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked targets.</returns>
	Task<IReadOnlyList<NutritionTarget>> ListAsync(AccountId accountId, TargetStatus status, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new target.
	/// </summary>
	/// <param name="target">The target.</param>
	void Add(NutritionTarget target);
	#endregion
}
