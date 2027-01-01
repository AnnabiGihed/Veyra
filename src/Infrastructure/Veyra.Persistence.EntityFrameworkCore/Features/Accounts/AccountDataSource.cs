namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports the account settings, feature choices, consents and device sign-ins. Token hashes are security data
///               and stay out.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class AccountDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region Properties
	/// <inheritdoc />
	public string Section => "account";
	#endregion

	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var account = await dbContext.Set<Account>().AsNoTracking()
			.Where(account => account.Id == accountId)
			.Select(account => new { account.Issuer, account.Subject, account.Name, account.Language, account.TimeZoneId, account.CreatedAtUtc })
			.SingleAsync(cancellationToken)
			.ConfigureAwait(false);
		var devices = await dbContext.Set<Account>().AsNoTracking()
			.Where(account => account.Id == accountId)
			.SelectMany(account => account.Sessions)
			.Select(session => new { session.FamilyId, session.IssuedAtUtc, session.ExpiresAtUtc, session.IsRevoked })
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var privacy = await dbContext.Set<PrivacySettings>().AsNoTracking()
			.SingleAsync(settings => settings.Id == accountId, cancellationToken)
			.ConfigureAwait(false);
		return new { account, devices, privacy.Features, privacy.Consents };
	}
	#endregion
}
