namespace Veyra.ApiService.Features.Activity;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Carries what a person filled in for a gym routine.
/// </summary>
public sealed record GymRoutineRequest
{
	#region Properties
	/// <summary>
	/// Gets the name.
	/// </summary>
	[Required]
	[StringLength(GymRoutine.MaximumNameLength)]
	public required string Name { get; init; }

	/// <summary>
	/// Gets the reminder for the workout.
	/// </summary>
	[StringLength(GymRoutine.MaximumNoteLength)]
	public string? Note { get; init; }

	/// <summary>
	/// Gets the exercises, in order.
	/// </summary>
	[Required]
	public required IReadOnlyList<PlannedExercise> Exercises { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the content of the routine.
	/// </summary>
	/// <returns>The content as the domain takes it.</returns>
	public RoutineContent ToContent() => new(Name, Note, Exercises);
	#endregion
}
