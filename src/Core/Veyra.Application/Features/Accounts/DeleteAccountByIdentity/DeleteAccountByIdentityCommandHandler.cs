namespace Veyra.Application.Features.Accounts.DeleteAccountByIdentity;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Accounts.Services;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes an account for the public web page. It never creates one, and it answers the same whether an account
///               existed or not.
/// </summary>
/// <param name="verifier">Verifies the Google ID token and spends its deletion challenge.</param>
/// <param name="staff">Knows the web client.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="erasure">Deletes the account with its recovery record.</param>
public sealed class DeleteAccountByIdentityCommandHandler(
	IGoogleSignInVerifier verifier,
	IStaffDirectory staff,
	IAccountRepository accounts,
	AccountErasure erasure) : ICommandHandler<DeleteAccountByIdentityCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteAccountByIdentityCommand request, CancellationToken cancellationToken)
	{
		var verified = await verifier.VerifyAsync(request.IdToken, ChallengePurpose.AccountDeletion, cancellationToken).ConfigureAwait(false);

		// The phone app deletes with its own session; only the web page may prove a deletion with a token alone (ADR-0020).
		if (verified.IsFailure || !staff.IsWebClient(verified.Value))
		{
			return Result.Failure(AccountErrors.SignInRefused, ResultExceptionType.AuthenticationRequired);
		}

		var identity = verified.Value;
		var account = await accounts.FindByIdentityAsync(identity.Issuer, identity.Subject, cancellationToken).ConfigureAwait(false);
		return await erasure.EraseAsync(account, cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
