namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says where a logged night comes from. Values are stored, so new ones are only appended.
/// </summary>
public enum SleepSource
{
	/// <summary>
	/// Typed in by the person.
	/// </summary>
	Manual = 0,

	/// <summary>
	/// Read from Health Connect.
	/// </summary>
	HealthConnect = 1,
}
