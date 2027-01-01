namespace Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says where a person works on a weekday. Values are stored, so new ones are only appended.
/// </summary>
public enum WorkLocation
{
	/// <summary>
	/// The person does not work.
	/// </summary>
	None = 0,

	/// <summary>
	/// The person travels to work.
	/// </summary>
	OnSite = 1,

	/// <summary>
	/// The person works from home.
	/// </summary>
	Remote = 2,
}
