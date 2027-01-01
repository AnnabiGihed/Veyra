namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The state of professional guidance.
/// </summary>
public enum GuidanceStatus
{
	/// <summary>
	/// Entered but not yet followed.
	/// </summary>
	Draft = 0,

	/// <summary>
	/// Followed by the meal proposals.
	/// </summary>
	Applied = 1,

	/// <summary>
	/// No longer followed.
	/// </summary>
	Ended = 2,
}
