namespace Veyra.Application.Features.Accounts.DeleteAccount;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Accounts.Services;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes the signed-in account.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="erasure">Deletes the account with its recovery record.</param>
public sealed class DeleteAccountCommandHandler(IAccountContext context, IAccountRepository accounts, AccountErasure erasure)
	: ICommandHandler<DeleteAccountCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return await erasure.EraseAsync(account, cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
