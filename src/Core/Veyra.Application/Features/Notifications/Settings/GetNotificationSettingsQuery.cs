namespace Veyra.Application.Features.Notifications.Settings;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the reminder choices.
/// </summary>
public sealed record GetNotificationSettingsQuery : IQuery<NotificationSettingsView>;
