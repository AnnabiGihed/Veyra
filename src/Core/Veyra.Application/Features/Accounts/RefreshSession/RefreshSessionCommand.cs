namespace Veyra.Application.Features.Accounts.RefreshSession;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exchanges a refresh token for new session tokens. It has no validator: every refusal is the same answer.
/// </summary>
/// <param name="RefreshToken">The token the device holds.</param>
public sealed record RefreshSessionCommand(string RefreshToken) : ICommand<SessionTokens>;
