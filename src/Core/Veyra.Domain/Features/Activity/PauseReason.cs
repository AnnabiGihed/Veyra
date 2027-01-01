namespace Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Why activity is paused.
/// </summary>
public enum PauseReason
{
	/// <summary>
	/// Rest.
	/// </summary>
	Rest = 0,

	/// <summary>
	/// Illness.
	/// </summary>
	Sick = 1,

	/// <summary>
	/// Injury.
	/// </summary>
	Injury = 2,
}
