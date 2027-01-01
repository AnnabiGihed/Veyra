namespace Veyra.Application.Features.Accounts.SignOut;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Ends the device session of the request and forgets its push token. Other devices stay signed in.
/// </summary>
/// <param name="context">The signed-in account and device.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="devices">Forgets the push tokens of ended sessions.</param>
/// <param name="clock">The clock.</param>
public sealed class SignOutCommandHandler(IAccountContext context, IAccountRepository accounts, IUnitOfWork unitOfWork, EndedSessionDevices devices, TimeProvider clock)
	: ICommandHandler<SignOutCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(SignOutCommand request, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (account is null)
		{
			return Result.Success();
		}

		account.EndSession(context.SessionFamilyId);
		await devices.RemoveAsync(account, clock.GetUtcNow(), cancellationToken).ConfigureAwait(false);

		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
