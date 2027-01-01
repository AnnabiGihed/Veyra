namespace Veyra.Persistence.EntityFrameworkCore.Features.Routines;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Routines;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores routine tasks in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class RoutineTaskRepository(VeyraDbContext dbContext) : IRoutineTaskRepository
{
	#region IRoutineTaskRepository Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyList<RoutineTask>> ListActiveAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await dbContext.Set<RoutineTask>()
			.Where(task => task.AccountId == accountId && !task.IsArchived)
			.OrderBy(task => task.Position).ThenBy(task => task.Id)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(RoutineTask task) => dbContext.Add(task);
	#endregion
}
