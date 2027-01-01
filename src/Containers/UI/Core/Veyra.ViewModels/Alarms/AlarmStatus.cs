namespace Veyra.ViewModels.Alarms;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Pairs an approved alarm with how it will reach the person.
/// </summary>
/// <param name="Alarm">The server's alarm.</param>
/// <param name="Delivery">The status on this phone.</param>
public sealed record AlarmStatus(AlarmView Alarm, AlarmDeliveryStatus Delivery);
