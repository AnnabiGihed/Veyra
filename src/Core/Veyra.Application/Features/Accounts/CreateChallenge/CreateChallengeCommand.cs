namespace Veyra.Application.Features.Accounts.CreateChallenge;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for a one-time challenge that starts a Google sign-in.
/// </summary>
/// <param name="Purpose">What the sign-in is for.</param>
public sealed record CreateChallengeCommand(ChallengePurpose Purpose) : ICommand<SignInChallenge>;
