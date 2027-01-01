namespace Veyra.Persistence.EntityFrameworkCore.Features.Operations;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Operations;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the audit log.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class AuditEntryRepository(VeyraDbContext dbContext) : IAuditEntryRepository
{
	#region IAuditEntryRepository Implementation
	/// <inheritdoc />
	public void Add(AuditEntry entry) => dbContext.Add(entry);

	/// <inheritdoc />
	public async Task<PageResult<AuditEntry>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
	{
		var all = dbContext.Set<AuditEntry>().AsNoTracking();
		var total = await all.CountAsync(cancellationToken).ConfigureAwait(false);
		var items = await all.OrderByDescending(row => row.OccurredAtUtc).ThenByDescending(row => row.Id)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new PageResult<AuditEntry>(items, page, pageSize, total);
	}
	#endregion
}
