namespace Veyra.Application.Features.Accounts.GetAccount;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Returns the settings of the signed-in account.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="accounts">The accounts.</param>
public sealed class GetAccountQueryHandler(IAccountContext context, IAccountRepository accounts) : IQueryHandler<GetAccountQuery, AccountProfile>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<AccountProfile>> Handle(GetAccountQuery request, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return account is null
			? Result.Failure<AccountProfile>(AccountErrors.NotFound, ResultExceptionType.NotFound)
			: AccountProfile.From(account);
	}
	#endregion
}
