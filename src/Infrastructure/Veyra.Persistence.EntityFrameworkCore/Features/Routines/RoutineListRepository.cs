namespace Veyra.Persistence.EntityFrameworkCore.Features.Routines;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Routines;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads and stages routine lists with Entity Framework Core.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class RoutineListRepository(VeyraDbContext dbContext) : IRoutineListRepository
{
	#region IRoutineListRepository Implementation
	/// <inheritdoc />
	public Task<RoutineList?> FindAsync(AccountId accountId, CancellationToken cancellationToken) =>
		dbContext.Set<RoutineList>().FirstOrDefaultAsync(list => list.Id == accountId, cancellationToken);

	/// <inheritdoc />
	public void Add(RoutineList list) => dbContext.Add(list);
	#endregion
}
