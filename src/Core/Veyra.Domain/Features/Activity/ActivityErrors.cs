namespace Veyra.Domain.Features.Activity;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of activity.
/// </summary>
public static class ActivityErrors
{
	#region Static Instances
	/// <summary>
	/// The planned activity does not exist.
	/// </summary>
	public static readonly Error PlanNotFound = new("Activity.Plan.NotFound", "The planned activity does not exist.");

	/// <summary>
	/// Check the weekday, the time, the duration and the minutes around it.
	/// </summary>
	public static readonly Error PlanInvalid = new("Activity.Plan.Invalid", "Check the weekday, the time, the duration and the minutes around it.");

	/// <summary>
	/// The plan changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Activity.Plan.VersionMismatch", "The plan changed since it was read.");

	/// <summary>
	/// The suggestion no longer holds.
	/// </summary>
	public static readonly Error RescheduleStale = new("Activity.Reschedule.Stale", "This suggestion no longer holds. Read the day again.");

	/// <summary>
	/// The activity does not exist.
	/// </summary>
	public static readonly Error SessionNotFound = new("Activity.Session.NotFound", "The activity does not exist.");

	/// <summary>
	/// An activity lasts 5 to 300 minutes, is not in the future, and an import needs a source identifier.
	/// </summary>
	public static readonly Error SessionInvalid = new("Activity.Session.Invalid", "An activity lasts 5 to 300 minutes, is not in the future, and an import needs a source identifier.");

	/// <summary>
	/// A pause cannot end before it starts.
	/// </summary>
	public static readonly Error PauseInvalid = new("Activity.Pause.Invalid", "A pause cannot end before it starts.");

	/// <summary>
	/// A pause is already running.
	/// </summary>
	public static readonly Error PauseOpen = new("Activity.Pause.Open", "A pause is already running.");

	/// <summary>
	/// No pause is running.
	/// </summary>
	public static readonly Error PauseNotFound = new("Activity.Pause.NotFound", "No pause is running.");

	/// <summary>
	/// Exercises that cannot be stored.
	/// </summary>
	public static readonly Error ExercisesInvalid = new("Activity.Exercises.Invalid", "Only strength training typed in by hand has exercises: up to 40, each with 1 to 50 sets that hold the values the exercise asks for.");

	/// <summary>
	/// An exercise code outside the list, or one sent with another measure.
	/// </summary>
	public static readonly Error ExerciseUnknown = new("Activity.Exercise.Unknown", "The exercise is not in the list.");

	/// <summary>
	/// The routine does not exist.
	/// </summary>
	public static readonly Error RoutineNotFound = new("Activity.Routine.NotFound", "The routine does not exist.");

	/// <summary>
	/// A routine that cannot be stored.
	/// </summary>
	public static readonly Error RoutineInvalid = new("Activity.Routine.Invalid", "A routine has a name and 1 to 40 exercises, each with 1 to 20 sets that hold the values the exercise asks for and a rest of at most 10 minutes.");

	/// <summary>
	/// The routine changed since it was read.
	/// </summary>
	public static readonly Error RoutineVersionMismatch = new("Activity.Routine.VersionMismatch", "The routine changed since it was read.");

	/// <summary>
	/// The account holds as many routines as allowed.
	/// </summary>
	public static readonly Error RoutineLimit = new("Activity.Routine.Limit", "An account holds at most 30 routines.");

	/// <summary>
	/// Steps are between 0 and 200000 and not in the future.
	/// </summary>
	public static readonly Error StepsInvalid = new("Activity.Steps.Invalid", "Steps are between 0 and 200000 and not in the future.");
	#endregion
}
