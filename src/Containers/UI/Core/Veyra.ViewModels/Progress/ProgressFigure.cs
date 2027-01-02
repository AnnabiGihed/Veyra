namespace Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What the bars of the gym progress count.
/// </summary>
public enum ProgressFigure
{
	/// <summary>
	/// The number of workouts.
	/// </summary>
	Workouts = 0,

	/// <summary>
	/// The trained minutes.
	/// </summary>
	Minutes = 1,

	/// <summary>
	/// The sets that were done.
	/// </summary>
	Sets = 2,

	/// <summary>
	/// The kilograms moved: weight times repetitions.
	/// </summary>
	Weight = 3,
}
