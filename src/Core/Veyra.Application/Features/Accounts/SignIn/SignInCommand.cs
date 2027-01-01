namespace Veyra.Application.Features.Accounts.SignIn;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exchanges a Google ID token for a device session. It has no validator: every refusal is the same answer.
/// </summary>
/// <param name="IdToken">The token Google issued.</param>
public sealed record SignInCommand(string IdToken) : ICommand<SessionTokens>;
