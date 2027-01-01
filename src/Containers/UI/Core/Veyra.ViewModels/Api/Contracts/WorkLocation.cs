namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says where a person works on a weekday. Values are stored, so new ones are only appended.
/// </summary>
public enum WorkLocation
{
	/// <summary>
	/// No work that day.
	/// </summary>
	None = 0,

	/// <summary>
	/// At the workplace.
	/// </summary>
	OnSite = 1,

	/// <summary>
	/// At home.
	/// </summary>
	Remote = 2,
}
