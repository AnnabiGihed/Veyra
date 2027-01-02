namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One exercise of a gym routine as it is sent to the server.
/// </summary>
/// <param name="Code">The identifier in the list, or <see langword="null"/> for an exercise of the person.</param>
/// <param name="Name">The name the person gave it, or <see langword="null"/> for a listed exercise.</param>
/// <param name="Measure">How it is measured.</param>
/// <param name="Sets">The planned sets.</param>
/// <param name="RestSeconds">The rest after each set in seconds, or <see langword="null"/> for none.</param>
public sealed record PlannedExercise(string? Code, string? Name, ExerciseMeasure Measure, IReadOnlyList<ExerciseSet> Sets, int? RestSeconds)
{
	#region Constants
	/// <summary>
	/// The most sets the server accepts for one exercise of a routine.
	/// </summary>
	public const int MaximumSets = 20;
	#endregion
}
