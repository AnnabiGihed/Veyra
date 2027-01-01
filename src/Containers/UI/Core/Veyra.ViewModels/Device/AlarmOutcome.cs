namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what an action on a sounding alarm led to, so that the phone can show it.
/// </summary>
/// <param name="Kind">What happened.</param>
/// <param name="Alarm">The alarm it happened to, or null when nothing changed.</param>
public sealed record AlarmOutcome(AlarmOutcomeKind Kind, ArmedAlarm? Alarm = null);
