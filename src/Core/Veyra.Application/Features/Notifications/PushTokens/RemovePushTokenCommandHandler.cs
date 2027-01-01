namespace Veyra.Application.Features.Notifications.PushTokens;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="RemovePushTokenCommand"/>. Removing a token that is already gone succeeds.
/// </summary>
/// <param name="context">The signed-in account and device.</param>
/// <param name="devices">The push devices.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class RemovePushTokenCommandHandler(IAccountContext context, IPushDeviceRepository devices, IUnitOfWork unitOfWork)
	: ICommandHandler<RemovePushTokenCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(RemovePushTokenCommand request, CancellationToken cancellationToken)
	{
		var known = await devices.ListAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		foreach (var device in known.Where(candidate => candidate.SessionFamilyId == context.SessionFamilyId))
		{
			devices.Remove(device);
		}

		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
