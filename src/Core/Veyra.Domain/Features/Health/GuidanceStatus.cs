namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The state of professional guidance.
/// </summary>
public enum GuidanceStatus
{
	/// <summary>
	/// Recorded but never applied.
	/// </summary>
	Draft = 0,

	/// <summary>
	/// Its applied revision limits the targets.
	/// </summary>
	Applied = 1,

	/// <summary>
	/// No longer in force.
	/// </summary>
	Ended = 2,
}
