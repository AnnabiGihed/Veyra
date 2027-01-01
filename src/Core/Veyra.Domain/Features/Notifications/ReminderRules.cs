namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the limits the planner applies.
/// </summary>
/// <param name="Choices">The choices of the person.</param>
/// <param name="WaterCap">The most water notifications a day, from the water settings.</param>
/// <param name="Zone">The home zone, which gives the day and the local time of an instant.</param>
/// <param name="Now">The current instant; what lies at or before it is not delivered or reported.</param>
public sealed record ReminderRules(NotificationSettingsDetails Choices, int WaterCap, TimeZoneInfo Zone, DateTimeOffset Now);
