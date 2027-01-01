namespace Veyra.Shared.Screens;

using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Records a gym workout while it goes on: choose a ready one, tick the sets, save.
/// </summary>
public partial class Gym
{
	#region Private Helpers
	/// <summary>
	/// Writes the day of an earlier workout.
	/// </summary>
	/// <param name="workout">The workout.</param>
	/// <returns>The day in the time zone of the phone, where it was done.</returns>
	private string StartedOn(PastWorkout workout) => Day(DateOnly.FromDateTime(workout.StartedAtUtc.ToLocalTime().DateTime));
	#endregion
}
