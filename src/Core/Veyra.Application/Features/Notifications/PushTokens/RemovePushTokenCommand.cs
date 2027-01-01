namespace Veyra.Application.Features.Notifications.PushTokens;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Removes the push token of the device of the request.
/// </summary>
public sealed record RemovePushTokenCommand : ICommand;
