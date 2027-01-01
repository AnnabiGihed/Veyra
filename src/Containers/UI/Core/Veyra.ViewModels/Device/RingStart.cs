namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the alarm that starts to sound and what happened to the one it took over from.
/// </summary>
/// <param name="Alarm">The alarm that sounds now.</param>
/// <param name="Displaced">What happened to the alarm that sounded before.</param>
public sealed record RingStart(ArmedAlarm Alarm, AlarmOutcome Displaced);
