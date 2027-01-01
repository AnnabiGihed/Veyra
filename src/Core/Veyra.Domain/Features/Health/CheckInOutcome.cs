namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What a person answered about a topic.
/// </summary>
public enum CheckInOutcome
{
	/// <summary>
	/// Discussed with a professional.
	/// </summary>
	Discussed = 0,

	/// <summary>
	/// Not now.
	/// </summary>
	NotNow = 1,

	/// <summary>
	/// Planned on a date.
	/// </summary>
	Planned = 2,
}
