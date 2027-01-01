namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

using Microsoft.EntityFrameworkCore;
using Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads accounts with their device sessions from PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class AccountRepository(VeyraDbContext dbContext) : BaseAsyncCommandRepository<Account, AccountId>(dbContext), IAccountRepository
{
	#region Public Methods
	/// <inheritdoc />
	public override Task<Account?> FindByIdAsync(AccountId id, CancellationToken ct = default) =>
		Accounts().FirstOrDefaultAsync(account => account.Id == id, ct);
	#endregion

	#region IAccountRepository Implementation
	/// <inheritdoc />
	public Task<Account?> FindByIdentityAsync(string issuer, string subject, CancellationToken cancellationToken) =>
		Accounts().FirstOrDefaultAsync(account => account.Issuer == issuer && account.Subject == subject, cancellationToken);

	/// <inheritdoc />
	public Task<Account?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken) =>
		Accounts().FirstOrDefaultAsync(account => account.Sessions.Any(session => session.TokenHash == tokenHash), cancellationToken);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Starts a query that loads the sessions with each account.
	/// </summary>
	/// <returns>The query.</returns>
	private IQueryable<Account> Accounts() => DbContext.Set<Account>().Include(account => account.Sessions);
	#endregion
}
