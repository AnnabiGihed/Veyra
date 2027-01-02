namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What the person filled in for a gym routine.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Note">A reminder for the workout, or <see langword="null"/>.</param>
/// <param name="Exercises">The exercises, in order.</param>
public sealed record GymRoutineRequest(string Name, string? Note, IReadOnlyList<PlannedExercise> Exercises)
{
	#region Constants
	/// <summary>
	/// The longest name the server accepts.
	/// </summary>
	public const int MaximumNameLength = 80;

	/// <summary>
	/// The longest note the server accepts.
	/// </summary>
	public const int MaximumNoteLength = 500;
	#endregion
}
