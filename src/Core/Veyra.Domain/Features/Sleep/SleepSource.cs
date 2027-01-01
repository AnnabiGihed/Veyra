namespace Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says where a logged night comes from. Values are stored, so new ones are only appended.
/// </summary>
public enum SleepSource
{
	/// <summary>
	/// The person entered it.
	/// </summary>
	Manual = 0,

	/// <summary>
	/// Health Connect on the phone.
	/// </summary>
	HealthConnect = 1,
}
