namespace Veyra.Application.Features.Notifications.Settings;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Replaces the reminder choices.
/// </summary>
/// <param name="Settings">The choices.</param>
/// <param name="ExpectedVersion">The version that was read; 0 before the first save.</param>
public sealed record SaveNotificationSettingsCommand(NotificationSettingsDetails Settings, int ExpectedVersion) : ICommand<NotificationSettingsView>;
