namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is one change to make on the phone.
/// </summary>
/// <param name="Alarm">The registry entry concerned.</param>
/// <param name="Register">How to register it, or null to cancel it.</param>
public sealed record AlarmOperation(RegisteredAlarm Alarm, AlarmDeliveryStatus? Register)
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether this removes a registration.
	/// </summary>
	public bool IsCancel => Register is null;
	#endregion
}
