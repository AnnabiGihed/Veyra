namespace Veyra.Infrastructure.Features.Activity;

using System.Text.Json;
using System.Text.Json.Serialization;
using Veyra.Application.Features.Activity;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Reads the exercise list from the file built into the server, once.
/// </summary>
public sealed class EmbeddedExerciseCatalog : IExerciseCatalog
{
	#region Constants
	/// <summary>
	/// The name of the embedded list.
	/// </summary>
	private const string ResourceName = "Veyra.Infrastructure.Features.Activity.exercises.json";
	#endregion

	#region Static Instances
	/// <summary>
	/// The way the file is written.
	/// </summary>
	private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
	#endregion

	#region Fields
	/// <summary>
	/// The exercises by code.
	/// </summary>
	private readonly Dictionary<string, GymExercise> byCode;
	#endregion

	#region Properties
	/// <inheritdoc />
	public IReadOnlyList<GymExercise> Exercises { get; }

	/// <inheritdoc />
	public IReadOnlyList<GymWorkout> Workouts { get; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="EmbeddedExerciseCatalog"/> class from the embedded file.
	/// </summary>
	/// <exception cref="InvalidOperationException">The file is missing or empty.</exception>
	public EmbeddedExerciseCatalog()
	{
		using var stream = typeof(EmbeddedExerciseCatalog).Assembly.GetManifestResourceStream(ResourceName)
			?? throw new InvalidOperationException($"The embedded file {ResourceName} is missing.");
		var file = JsonSerializer.Deserialize<ExerciseFile>(stream, Options)
			?? throw new InvalidOperationException($"The embedded file {ResourceName} is empty.");
		Exercises = [.. file.Exercises.Select(row => new GymExercise(row.Code, new LocalizedText(row.En, row.Fr, row.Nl), row.Area, row.Measure))];
		Workouts = [.. file.Workouts.Select(row => new GymWorkout(row.Code, new LocalizedText(row.En, row.Fr, row.Nl), row.Exercises))];
		byCode = Exercises.ToDictionary(exercise => exercise.Code, StringComparer.Ordinal);
	}
	#endregion

	#region IExerciseCatalog Implementation
	/// <inheritdoc />
	public GymExercise? Find(string code) => byCode.GetValueOrDefault(code);
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 01-2027
	/// Purpose     : The content of the embedded file.
	/// </summary>
	/// <param name="Exercises">The exercises.</param>
	/// <param name="Workouts">The ready workouts.</param>
	private sealed record ExerciseFile(IReadOnlyList<ExerciseRow> Exercises, IReadOnlyList<WorkoutRow> Workouts);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 01-2027
	/// Purpose     : An exercise as written in the file.
	/// </summary>
	/// <param name="Code">The stable code.</param>
	/// <param name="En">The English name.</param>
	/// <param name="Fr">The French name.</param>
	/// <param name="Nl">The Dutch name.</param>
	/// <param name="Area">The part of the body.</param>
	/// <param name="Measure">What its sets count.</param>
	private sealed record ExerciseRow(string Code, string En, string Fr, string Nl, BodyArea Area, ExerciseMeasure Measure);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 01-2027
	/// Purpose     : A ready workout as written in the file.
	/// </summary>
	/// <param name="Code">The stable code.</param>
	/// <param name="En">The English name.</param>
	/// <param name="Fr">The French name.</param>
	/// <param name="Nl">The Dutch name.</param>
	/// <param name="Exercises">The codes of its exercises.</param>
	private sealed record WorkoutRow(string Code, string En, string Fr, string Nl, IReadOnlyList<string> Exercises);
	#endregion
}
