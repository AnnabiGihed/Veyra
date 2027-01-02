namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : A gym routine as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the routine.</param>
/// <param name="Name">The name.</param>
/// <param name="Note">The reminder for the workout, or null.</param>
/// <param name="Exercises">The exercises, in order, each with the time its sets were planned.</param>
/// <param name="Version">The version for the next change.</param>
public sealed record GymRoutineView(
	Guid Id,
	string Name,
	string? Note,
	IReadOnlyList<RoutineExercise> Exercises,
	int Version)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a routine.
	/// </summary>
	/// <param name="routine">The routine.</param>
	/// <returns>The view.</returns>
	public static GymRoutineView From(GymRoutine routine) => new(routine.Id.Value, routine.Name, routine.Note, routine.Exercises, routine.Version);
	#endregion
}
