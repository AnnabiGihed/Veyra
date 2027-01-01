namespace Veyra.Persistence.EntityFrameworkCore.Features.HealthConnect;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.HealthConnect;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads and stages the markers of deleted imports.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class DeletedImportRepository(VeyraDbContext dbContext) : IDeletedImportRepository
{
	#region IDeletedImportRepository Implementation
	/// <inheritdoc />
	public Task<bool> ContainsAsync(AccountId accountId, ImportedRecordKind kind, string sourceHash, CancellationToken cancellationToken) =>
		dbContext.Set<DeletedImport>().AnyAsync(row => row.AccountId == accountId && row.Kind == kind && row.SourceHash == sourceHash, cancellationToken);

	/// <inheritdoc />
	public void Add(DeletedImport deletedImport) => dbContext.Add(deletedImport);
	#endregion
}
