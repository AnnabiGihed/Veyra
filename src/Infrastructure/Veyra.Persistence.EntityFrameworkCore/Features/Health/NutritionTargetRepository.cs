namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Implements <see cref="INutritionTargetRepository"/> on the database.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class NutritionTargetRepository(VeyraDbContext dbContext) : INutritionTargetRepository
{
	#region INutritionTargetRepository Implementation
	/// <inheritdoc />
	public Task<NutritionTarget?> FindAsync(AccountId accountId, NutritionTargetId id, CancellationToken cancellationToken) =>
		dbContext.Set<NutritionTarget>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<NutritionTarget>> ListAsync(AccountId accountId, TargetStatus status, CancellationToken cancellationToken) =>
		await dbContext.Set<NutritionTarget>()
			.Where(row => row.AccountId == accountId && row.Status == status)
			.OrderByDescending(row => row.DecidedAtUtc)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(NutritionTarget target) =>
		dbContext.Add(target);
	#endregion
}
