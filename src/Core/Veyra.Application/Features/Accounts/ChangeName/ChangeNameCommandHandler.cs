namespace Veyra.Application.Features.Accounts.ChangeName;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Applies a new name to the account.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class ChangeNameCommandHandler(IAccountContext context, IAccountRepository accounts, IUnitOfWork unitOfWork)
	: ICommandHandler<ChangeNameCommand, AccountProfile>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<AccountProfile>> Handle(ChangeNameCommand request, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (account is null)
		{
			return Result.Failure<AccountProfile>(AccountErrors.NotFound, ResultExceptionType.NotFound);
		}

		var changed = account.ChangeName(request.Name);
		if (changed.IsSuccess)
		{
			changed = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		}

		return changed.IsFailure
			? Result.Failure<AccountProfile>(changed.Error, changed.ResultExceptionType)
			: AccountProfile.From(account);
	}
	#endregion
}
