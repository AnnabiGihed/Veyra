namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Why activity is paused.
/// </summary>
public enum PauseReason
{
	/// <summary>
	/// A planned rest.
	/// </summary>
	Rest = 0,

	/// <summary>
	/// Illness.
	/// </summary>
	Sick = 1,

	/// <summary>
	/// An injury.
	/// </summary>
	Injury = 2,
}
