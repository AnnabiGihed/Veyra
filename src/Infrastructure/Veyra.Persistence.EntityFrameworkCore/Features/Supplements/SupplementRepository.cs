namespace Veyra.Persistence.EntityFrameworkCore.Features.Supplements;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Supplements;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Supplements;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Implements <see cref="ISupplementRepository"/> on the database.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class SupplementRepository(VeyraDbContext dbContext) : ISupplementRepository
{
	#region ISupplementRepository Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyList<Supplement>> ListAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await dbContext.Set<Supplement>().AsNoTracking()
			.Where(row => row.AccountId == accountId && !row.IsArchived)
			.OrderBy(row => row.Name)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<Supplement?> FindAsync(AccountId accountId, SupplementId id, CancellationToken cancellationToken) =>
		dbContext.Set<Supplement>().FirstOrDefaultAsync(row => row.AccountId == accountId && row.Id == id && !row.IsArchived, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<SupplementDose>> ListDosesAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken) =>
		await dbContext.Set<SupplementDose>()
			.Where(row => row.AccountId == accountId && row.Date == day)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(Supplement supplement) =>
		dbContext.Add(supplement);

	/// <inheritdoc />
	public void Add(SupplementDose dose) =>
		dbContext.Add(dose);
	#endregion
}
