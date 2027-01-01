namespace Veyra.Application.Features.Accounts.RefreshSession;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Accounts.Services;
using Veyra.Application.Features.Notifications;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Renews a device session. A refused repeat ends the device session, and that is saved before the refusal is
///               returned.
/// </summary>
/// <param name="accounts">The accounts.</param>
/// <param name="tokens">Issues the access token.</param>
/// <param name="unitOfWork">Saves the rotation or the revocation.</param>
/// <param name="clock">The clock.</param>
/// <param name="devices">Forgets the push token of a session that a reused token ends.</param>
public sealed class RefreshSessionCommandHandler(
	IAccountRepository accounts,
	IAccessTokenIssuer tokens,
	IUnitOfWork unitOfWork,
	TimeProvider clock,
	EndedSessionDevices devices) : ICommandHandler<RefreshSessionCommand, SessionTokens>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SessionTokens>> Handle(RefreshSessionCommand request, CancellationToken cancellationToken)
	{
		var presentedHash = RefreshToken.Hash(request.RefreshToken);
		var account = await accounts.FindByTokenHashAsync(presentedHash, cancellationToken).ConfigureAwait(false);
		if (account is null)
		{
			return Result.Failure<SessionTokens>(AccountErrors.SessionRefused, ResultExceptionType.AuthenticationRequired);
		}

		var now = clock.GetUtcNow();
		var next = RefreshToken.Create();
		var rotation = account.Rotate(presentedHash, RefreshToken.Hash(next), now);
		await devices.RemoveAsync(account, now, cancellationToken).ConfigureAwait(false);

		// A failed save is a conflict even for a refused token: a concurrent request changed the session, and a new attempt settles it.
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		if (saved.IsFailure)
		{
			return Result.Failure<SessionTokens>(saved.Error, saved.ResultExceptionType);
		}

		if (rotation.IsFailure)
		{
			return Result.Failure<SessionTokens>(rotation.Error, rotation.ResultExceptionType);
		}

		var accessToken = tokens.Issue(account.Id, rotation.Value, now);
		return new SessionTokens(accessToken.Value, accessToken.ExpiresAtUtc, next);
	}
	#endregion
}
