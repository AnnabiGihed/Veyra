namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stages deletion records in the unit of work that deletes the account.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class ErasureLog(VeyraDbContext dbContext) : IErasureLog
{
	#region IErasureLog Implementation
	/// <inheritdoc />
	public void Record(AccountId accountId, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(accountId);
		dbContext.Add(new ErasureRecord(accountId.Value, now));
	}
	#endregion
}
