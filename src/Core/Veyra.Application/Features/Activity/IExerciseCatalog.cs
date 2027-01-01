namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Reads the exercises and ready workouts that ship with the server.
/// </summary>
public interface IExerciseCatalog
{
	#region Properties
	/// <summary>
	/// Gets every exercise, grouped by the part of the body.
	/// </summary>
	IReadOnlyList<GymExercise> Exercises { get; }

	/// <summary>
	/// Gets the ready workouts.
	/// </summary>
	IReadOnlyList<GymWorkout> Workouts { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Finds an exercise by its code.
	/// </summary>
	/// <param name="code">The stable code.</param>
	/// <returns>The exercise, or null when the list does not hold it.</returns>
	GymExercise? Find(string code);
	#endregion
}
