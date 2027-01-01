namespace Veyra.Application.Features.Accounts.CreateChallenge;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates sign-in challenges.
/// </summary>
/// <param name="verifier">Creates and spends the challenges.</param>
public sealed class CreateChallengeCommandHandler(IGoogleSignInVerifier verifier) : ICommandHandler<CreateChallengeCommand, SignInChallenge>
{
	#region Public Methods
	/// <inheritdoc />
	public Task<Result<SignInChallenge>> Handle(CreateChallengeCommand request, CancellationToken cancellationToken) =>
		verifier.CreateChallengeAsync(request.Purpose, cancellationToken);
	#endregion
}
