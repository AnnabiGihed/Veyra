namespace Veyra.Application.Tests.Features.Health;

using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for a target store holding one target.
/// </summary>
/// <param name="target">The target.</param>
internal sealed class OneTarget(NutritionTarget target) : INutritionTargetRepository
{
	#region INutritionTargetRepository Implementation
	/// <inheritdoc />
	public Task<NutritionTarget?> FindAsync(AccountId accountId, NutritionTargetId id, CancellationToken cancellationToken) =>
		Task.FromResult<NutritionTarget?>(target);

	/// <inheritdoc />
	public Task<IReadOnlyList<NutritionTarget>> ListAsync(AccountId accountId, TargetStatus status, CancellationToken cancellationToken) =>
		Task.FromResult<IReadOnlyList<NutritionTarget>>(target.Status == status ? [target] : []);

	/// <inheritdoc />
	public void Add(NutritionTarget target) => throw new NotSupportedException();
	#endregion
}
