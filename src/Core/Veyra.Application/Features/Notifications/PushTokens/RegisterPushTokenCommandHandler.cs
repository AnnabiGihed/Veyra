namespace Veyra.Application.Features.Notifications.PushTokens;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="RegisterPushTokenCommand"/>. One device session holds one token, and a token belongs to
///               one device over all accounts. Of two registrations of one token at once, one is answered with a conflict.
/// </summary>
/// <param name="context">The signed-in account and device.</param>
/// <param name="devices">The push devices.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class RegisterPushTokenCommandHandler(IAccountContext context, IPushDeviceRepository devices, IUnitOfWork unitOfWork, TimeProvider clock)
	: ICommandHandler<RegisterPushTokenCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(RegisterPushTokenCommand request, CancellationToken cancellationToken)
	{
		var known = await devices.ListAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var now = clock.GetUtcNow();
		var device = known.FirstOrDefault(candidate => candidate.SessionFamilyId == context.SessionFamilyId);
		if (device is null)
		{
			var registered = PushDevice.Register(context.AccountId, context.SessionFamilyId, request.Token, now);
			if (registered.IsFailure)
			{
				return registered.ForwardFailure();
			}

			devices.Add(registered.Value);
		}
		else
		{
			var refreshed = device.Refresh(request.Token, now);
			if (refreshed.IsFailure)
			{
				return refreshed;
			}
		}

		// The token moves with the phone: whoever held it before would otherwise receive the hints of this account.
		var holders = await devices.ListByTokenAsync(request.Token, cancellationToken).ConfigureAwait(false);
		foreach (var stale in holders.Where(candidate => candidate.SessionFamilyId != context.SessionFamilyId))
		{
			devices.Remove(stale);
		}

		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
