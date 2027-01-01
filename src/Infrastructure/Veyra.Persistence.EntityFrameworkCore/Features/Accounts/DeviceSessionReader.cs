namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Answers the per-request session check with one indexed query and without loading the account.
/// </summary>
/// <param name="dbContext">The database context.</param>
/// <param name="clock">The clock.</param>
public sealed class DeviceSessionReader(VeyraDbContext dbContext, TimeProvider clock) : IDeviceSessionReader
{
	#region IDeviceSessionReader Implementation
	/// <inheritdoc />
	public Task<string?> FindActiveSubjectAsync(AccountId accountId, Guid familyId, CancellationToken cancellationToken)
	{
		var now = clock.GetUtcNow();
		return dbContext.Set<Account>()
			.AsNoTracking()
			.Where(account => account.Id == accountId
				&& account.Sessions.Any(session => session.FamilyId == familyId && !session.IsRevoked && session.RotatedAtUtc == null && session.ExpiresAtUtc > now))
			.Select(account => account.Subject)
			.FirstOrDefaultAsync(cancellationToken);
	}
	#endregion
}
