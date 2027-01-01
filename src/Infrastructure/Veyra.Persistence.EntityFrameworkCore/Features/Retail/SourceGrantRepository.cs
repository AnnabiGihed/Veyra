namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Retail;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the decisions about price sources in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class SourceGrantRepository(VeyraDbContext dbContext) : ISourceGrantRepository
{
	#region ISourceGrantRepository Implementation
	/// <inheritdoc />
	public Task<SourceGrant?> FindAsync(string sourceName, CancellationToken cancellationToken) =>
		dbContext.Set<SourceGrant>().FirstOrDefaultAsync(grant => grant.SourceName == sourceName, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<SourceGrant>> ListAsync(CancellationToken cancellationToken) =>
		await dbContext.Set<SourceGrant>().AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(SourceGrant grant) => dbContext.Add(grant);
	#endregion
}
