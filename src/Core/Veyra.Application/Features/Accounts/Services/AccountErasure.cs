namespace Veyra.Application.Features.Accounts.Services;

using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes an account, for the app and the web page alike. The database removes every private record with it,
///               which also ends all device sessions at once.
/// </summary>
/// <param name="accounts">The accounts.</param>
/// <param name="erasures">Records the deletion for recovery.</param>
/// <param name="unitOfWork">Saves both together.</param>
/// <param name="clock">The clock.</param>
public sealed class AccountErasure(IAccountRepository accounts, IErasureLog erasures, IUnitOfWork unitOfWork, TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Deletes an account and records the deletion in the same save.
	/// </summary>
	/// <param name="account">The account, or <see langword="null"/> when there is none.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success, also without an account, or a conflict when another request changed the account first.</returns>
	public async Task<Result> EraseAsync(Account? account, CancellationToken cancellationToken)
	{
		if (account is null)
		{
			return Result.Success();
		}

		await accounts.DeleteAsync(account, cancellationToken).ConfigureAwait(false);
		erasures.Record(account.Id, clock.GetUtcNow());
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
