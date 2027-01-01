namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The kind of activity.
/// </summary>
public enum ActivityKind
{
	/// <summary>
	/// Walking.
	/// </summary>
	Walk = 0,

	/// <summary>
	/// Running.
	/// </summary>
	Run = 1,

	/// <summary>
	/// Cycling.
	/// </summary>
	Cycle = 2,

	/// <summary>
	/// Strength training.
	/// </summary>
	Strength = 3,

	/// <summary>
	/// Swimming.
	/// </summary>
	Swim = 4,

	/// <summary>
	/// Yoga or comparable mobility work.
	/// </summary>
	Yoga = 5,

	/// <summary>
	/// A sport played in a team.
	/// </summary>
	TeamSport = 6,

	/// <summary>
	/// An activity of none of the other kinds.
	/// </summary>
	Other = 7,
}
