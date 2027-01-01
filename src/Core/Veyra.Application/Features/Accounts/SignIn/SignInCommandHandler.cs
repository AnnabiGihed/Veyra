namespace Veyra.Application.Features.Accounts.SignIn;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Accounts.Services;
using Veyra.Application.Features.Notifications;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Signs a person in: verifies the identity, finds or creates the account and starts a device session.
/// </summary>
/// <param name="verifier">Verifies the Google ID token.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="privacy">The feature choices, created with every feature off for a new account.</param>
/// <param name="staff">Refuses strangers at the admin client, and decides whether the session is a staff session.</param>
/// <param name="tokens">Issues the access token.</param>
/// <param name="unitOfWork">Saves the account and its session together.</param>
/// <param name="clock">The clock.</param>
/// <param name="devices">Forgets the push token of a device that this sign-in evicts.</param>
public sealed class SignInCommandHandler(
	IGoogleSignInVerifier verifier,
	IAccountRepository accounts,
	IPrivacySettingsRepository privacy,
	IStaffDirectory staff,
	IAccessTokenIssuer tokens,
	IUnitOfWork unitOfWork,
	TimeProvider clock,
	EndedSessionDevices devices) : ICommandHandler<SignInCommand, SessionTokens>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SessionTokens>> Handle(SignInCommand request, CancellationToken cancellationToken)
	{
		var verified = await verifier.VerifyAsync(request.IdToken, ChallengePurpose.SignIn, cancellationToken).ConfigureAwait(false);
		if (verified.IsFailure || staff.IsRefused(verified.Value))
		{
			return Result.Failure<SessionTokens>(AccountErrors.SignInRefused, ResultExceptionType.AuthenticationRequired);
		}

		var now = clock.GetUtcNow();
		var identity = verified.Value;
		var account = await accounts.FindByIdentityAsync(identity.Issuer, identity.Subject, cancellationToken).ConfigureAwait(false)
			?? await CreateAccountAsync(identity, now, cancellationToken).ConfigureAwait(false);
		var refreshToken = RefreshToken.Create();
		var session = account.StartSession(RefreshToken.Hash(refreshToken), staff.KindFor(identity), now);
		await devices.RemoveAsync(account, now, cancellationToken).ConfigureAwait(false);

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		if (saved.IsFailure)
		{
			return Result.Failure<SessionTokens>(saved.Error, saved.ResultExceptionType);
		}

		var accessToken = tokens.Issue(account.Id, session, now);
		return new SessionTokens(accessToken.Value, accessToken.ExpiresAtUtc, refreshToken);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages a new account with every feature off.
	/// </summary>
	/// <param name="identity">The verified identity.</param>
	/// <param name="now">The moment of the sign-in.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The new account.</returns>
	private async Task<Account> CreateAccountAsync(VerifiedIdentity identity, DateTimeOffset now, CancellationToken cancellationToken)
	{
		var account = Account.Create(identity.Issuer, identity.Subject, now);
		await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
		await privacy.AddAsync(PrivacySettings.Create(account.Id), cancellationToken).ConfigureAwait(false);
		return account;
	}
	#endregion
}
