namespace Veyra.Persistence.EntityFrameworkCore.Features.HealthConnect;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds the number of deleted imports to the account export; the hashes are internal keys and stay out.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class HealthConnectDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public string Section => "healthConnect";

	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var deleted = await dbContext.Set<DeletedImport>()
			.CountAsync(row => row.AccountId == accountId, cancellationToken)
			.ConfigureAwait(false);
		return new { DeletedImports = deleted };
	}
	#endregion
}
