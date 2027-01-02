namespace Veyra.ViewModels.Screens;

using System.Globalization;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Guides;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Finds and names gym exercises and prepares them with the sets of the last time, for every screen that
///               chooses one.
/// </summary>
/// <param name="localizer">The language of the app.</param>
/// <param name="guides">What is known about the exercises.</param>
public sealed class ExerciseChooser(ILocalizer localizer, ExerciseGuides guides)
{
	#region Fields
	/// <summary>
	/// The exercises of the server; empty until they were read once.
	/// </summary>
	private IReadOnlyList<ExerciseView> exercises = [];

	/// <summary>
	/// The last time of each exercise, newest first.
	/// </summary>
	private IReadOnlyList<LastExerciseView> lastTimes = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the part of the body whose exercises are shown, or <see langword="null"/> for the whole body.
	/// </summary>
	public BodyArea? Area { get; set; }

	/// <summary>
	/// Gets or sets what the shown exercises need, or <see langword="null"/> for everything.
	/// </summary>
	public ExerciseEquipment? Equipment { get; set; }

	/// <summary>
	/// Gets or sets the text searched in the names of all exercises.
	/// </summary>
	public string Term { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the name of an exercise that is not listed.
	/// </summary>
	public string OwnName { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets how the exercise that is not listed is measured.
	/// </summary>
	public ExerciseMeasure OwnMeasure { get; set; } = ExerciseMeasure.WeightAndReps;

	/// <summary>
	/// Gets or sets the code of the exercise whose guide is open, or <see langword="null"/>.
	/// </summary>
	public string? Explained { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Takes what was read.
	/// </summary>
	/// <param name="listed">The exercises of the server.</param>
	/// <param name="last">The last time of each exercise, newest first.</param>
	public void Fill(IReadOnlyList<ExerciseView> listed, IReadOnlyList<LastExerciseView> last)
	{
		exercises = listed;
		lastTimes = last;
	}

	/// <summary>
	/// Lists the exercises to choose from: the found ones, or those of the chosen part of the body. Known ones come first.
	/// </summary>
	/// <returns>The exercises this version can measure.</returns>
	public IReadOnlyList<ExerciseView> FindExercises()
	{
		var term = Term.Trim();
		var found = exercises.Where(exercise => term.Length == 0 ? Area is null || exercise.Area == Area : Contains(exercise.Name, term));
		return
		[
			.. found
				.Where(exercise => Enum.IsDefined(exercise.Measure) && (Equipment is null || guides.FindFacts(exercise.Code)?.Equipment == Equipment))
				.OrderByDescending(exercise => FindLast(exercise.Code, null, exercise.Measure) is not null)
				.ThenBy(exercise => exercise.Name, StringComparer.Create(localizer.Culture, ignoreCase: true)),
		];
	}

	/// <summary>
	/// Finds a listed exercise.
	/// </summary>
	/// <param name="code">The identifier in the list, or <see langword="null"/>.</param>
	/// <returns>The exercise, or <see langword="null"/> when it is not listed.</returns>
	public ExerciseView? Find(string? code) => exercises.FirstOrDefault(exercise => string.Equals(exercise.Code, code, StringComparison.Ordinal));

	/// <summary>
	/// Names an exercise. One that left the list keeps its code, so that its sets stay visible.
	/// </summary>
	/// <param name="code">The identifier in the list, or <see langword="null"/>.</param>
	/// <param name="name">The name the person gave it, or <see langword="null"/>.</param>
	/// <returns>The name to show.</returns>
	public string NameOf(string? code, string? name) => name ?? Find(code)?.Name ?? code ?? string.Empty;

	/// <summary>
	/// Finds the last time an exercise was done in the same measure.
	/// </summary>
	/// <param name="code">The identifier in the list, or <see langword="null"/>.</param>
	/// <param name="name">The name the person gave it, or <see langword="null"/>.</param>
	/// <param name="measure">How it is measured.</param>
	/// <returns>The last time, or <see langword="null"/>.</returns>
	public LastExerciseView? FindLast(string? code, string? name, ExerciseMeasure measure) => lastTimes.FirstOrDefault(last =>
		last.Exercise.Measure == measure
		&& string.Equals(last.Exercise.Code, code, StringComparison.Ordinal)
		&& string.Equals(last.Exercise.Name, name, StringComparison.OrdinalIgnoreCase));

	/// <summary>
	/// Prepares a listed exercise with the sets of the last time.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	/// <returns>The exercise with no set done.</returns>
	public DraftExercise Prepare(ExerciseView exercise)
	{
		ArgumentNullException.ThrowIfNull(exercise);
		return DraftExercise.Create(exercise.Code, null, exercise.Measure, exercise.Area, FindLast(exercise.Code, null, exercise.Measure)?.Exercise.Sets);
	}

	/// <summary>
	/// Prepares the exercises of a ready workout that are still listed, with the sets of the last time.
	/// </summary>
	/// <param name="workout">The ready workout.</param>
	/// <returns>The exercises with no set done.</returns>
	public IReadOnlyList<DraftExercise> PrepareReady(WorkoutView workout)
	{
		ArgumentNullException.ThrowIfNull(workout);
		return [.. workout.Exercises.Select(Find).OfType<ExerciseView>().Where(exercise => Enum.IsDefined(exercise.Measure)).Select(Prepare)];
	}

	/// <summary>
	/// Prepares the exercise that is not listed.
	/// </summary>
	/// <returns>The exercise with no set done, or <see langword="null"/> when it has no name yet.</returns>
	public DraftExercise? PrepareOwn()
	{
		var name = OwnName.Trim();
		return name.Length == 0 ? null : DraftExercise.Create(null, name, OwnMeasure, null, FindLast(null, name, OwnMeasure)?.Exercise.Sets);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Compares without accents and capitals, because people search "developpe" for "développé".
	/// </summary>
	/// <param name="name">The name of an exercise.</param>
	/// <param name="term">The searched text.</param>
	/// <returns><see langword="true"/> when the name contains it.</returns>
	private bool Contains(string name, string term) =>
		localizer.Culture.CompareInfo.IndexOf(name, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
	#endregion
}
