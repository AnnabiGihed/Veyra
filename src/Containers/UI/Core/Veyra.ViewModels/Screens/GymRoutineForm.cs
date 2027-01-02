namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Holds a gym routine while it is edited.
/// </summary>
public sealed class GymRoutineForm
{
	#region Properties
	/// <summary>
	/// Gets the routine being changed, or <see langword="null"/> for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	public int Version { get; private init; }

	/// <summary>
	/// Gets or sets the name.
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the reminder for the workout.
	/// </summary>
	public string? Note { get; set; }

	/// <summary>
	/// Gets or sets the exercises, in order. No set of them is ever ticked.
	/// </summary>
	public IReadOnlyList<DraftExercise> Exercises { get; set; } = [];
	#endregion

	#region Factory Methods
	/// <summary>
	/// Takes the values of a saved routine.
	/// </summary>
	/// <param name="routine">The saved routine.</param>
	/// <returns>A form whose saving replaces the routine.</returns>
	public static GymRoutineForm From(GymRoutineView routine)
	{
		ArgumentNullException.ThrowIfNull(routine);
		return new GymRoutineForm
		{
			Id = routine.Id,
			Version = routine.Version,
			Name = routine.Name,
			Note = routine.Note,
			Exercises =
			[
				.. routine.Exercises.Select(exercise =>
					DraftExercise.Create(exercise.Code, exercise.Name, exercise.Measure, null, exercise.Sets) with { RestSeconds = exercise.RestSeconds }),
			],
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Names the first reason why the server would refuse the routine.
	/// </summary>
	/// <returns>The key of the message, or <see langword="null"/>.</returns>
	public string? FindProblem()
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			return "Common.NameMissing";
		}

		if (Exercises.Count == 0)
		{
			return "Routine.NoExercise";
		}

		return FindInvalidExercise() is null ? null : "Routine.SetInvalid";
	}

	/// <summary>
	/// Finds the first exercise without a set or with a set that is not filled in completely.
	/// </summary>
	/// <returns>Its position, or <see langword="null"/>.</returns>
	public int? FindInvalidExercise()
	{
		var position = Exercises.ToList().FindIndex(exercise => exercise.Sets.Count == 0 || !exercise.Sets.All(set => set.Values.Fits(exercise.Measure)));
		return position < 0 ? null : position;
	}

	/// <summary>
	/// Builds the values the server takes.
	/// </summary>
	/// <param name="name">The name, which differs from the form for a copy.</param>
	/// <returns>What the server stores.</returns>
	public GymRoutineRequest ToRequest(string name) =>
		new(name.Trim(), string.IsNullOrWhiteSpace(Note) ? null : Note.Trim(), [.. Exercises.Select(exercise => exercise.ToPlanned())]);
	#endregion
}
