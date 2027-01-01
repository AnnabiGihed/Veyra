namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates and spends sign-in challenges with single statements outside the unit of work, so that a spent
///               challenge stays spent when the sign-in is refused.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class SignInChallengeStore(VeyraDbContext dbContext) : ISignInChallengeStore
{
	#region ISignInChallengeStore Implementation
	/// <inheritdoc />
	public async Task<bool> TryCreateAsync(string nonceHash, DateTimeOffset expiresAtUtc, DateTimeOffset now, CancellationToken cancellationToken)
	{
		await dbContext.Set<SignInChallengeRow>().Where(row => row.ExpiresAtUtc <= now).ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
		var inserted = await dbContext.Database
			.ExecuteSqlAsync(
				$"""INSERT INTO accounts.sign_in_challenges ("NonceHash", "ExpiresAtUtc") VALUES ({nonceHash}, {expiresAtUtc.ToUniversalTime()}) ON CONFLICT DO NOTHING""",
				cancellationToken)
			.ConfigureAwait(false);
		return inserted == 1;
	}

	/// <inheritdoc />
	public async Task<bool> TrySpendAsync(string nonceHash, DateTimeOffset now, CancellationToken cancellationToken)
	{
		var deleted = await dbContext.Set<SignInChallengeRow>()
			.Where(row => row.NonceHash == nonceHash && row.ExpiresAtUtc > now)
			.ExecuteDeleteAsync(cancellationToken)
			.ConfigureAwait(false);
		return deleted == 1;
	}
	#endregion
}
