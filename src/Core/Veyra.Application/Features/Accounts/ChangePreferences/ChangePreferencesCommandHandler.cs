namespace Veyra.Application.Features.Accounts.ChangePreferences;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Applies new account preferences.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class ChangePreferencesCommandHandler(IAccountContext context, IAccountRepository accounts, IUnitOfWork unitOfWork)
	: ICommandHandler<ChangePreferencesCommand, AccountProfile>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<AccountProfile>> Handle(ChangePreferencesCommand request, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (account is null)
		{
			return Result.Failure<AccountProfile>(AccountErrors.NotFound, ResultExceptionType.NotFound);
		}

		var changed = account.ChangePreferences(request.Language, request.TimeZoneId);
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
