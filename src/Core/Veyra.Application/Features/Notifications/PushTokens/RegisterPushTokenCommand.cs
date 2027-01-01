namespace Veyra.Application.Features.Notifications.PushTokens;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers the push token of the device of the request.
/// </summary>
/// <param name="Token">The token.</param>
public sealed record RegisterPushTokenCommand(string Token) : ICommand;
