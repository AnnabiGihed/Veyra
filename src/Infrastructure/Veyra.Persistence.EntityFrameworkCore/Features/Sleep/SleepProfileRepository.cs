namespace Veyra.Persistence.EntityFrameworkCore.Features.Sleep;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Sleep;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Sleep;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores sleep profiles in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class SleepProfileRepository(VeyraDbContext dbContext) : ISleepProfileRepository
{
	#region ISleepProfileRepository Implementation
	/// <inheritdoc />
	public Task<SleepProfile?> FindAsync(AccountId accountId, CancellationToken cancellationToken) =>
		dbContext.Set<SleepProfile>().FirstOrDefaultAsync(profile => profile.Id == accountId, cancellationToken);

	/// <inheritdoc />
	public void Add(SleepProfile profile) => dbContext.Add(profile);
	#endregion
}
