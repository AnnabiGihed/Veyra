namespace Veyra.Domain.Features.Activity;

using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : An exercise done in a gym session: one from the list by its code, or one the person named.
/// </summary>
/// <param name="Code">The stable code in the exercise list, or null for an own exercise.</param>
/// <param name="Name">The name the person gave, or null for an exercise from the list.</param>
/// <param name="Measure">What its sets count.</param>
/// <param name="Sets">The sets in the order they were done.</param>
public sealed record DoneExercise(
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Code,
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Name,
	ExerciseMeasure Measure,
	IReadOnlyList<ExerciseSet> Sets)
{
	#region Constants
	/// <summary>
	/// The longest name of an own exercise.
	/// </summary>
	public const int MaximumNameLength = 80;

	/// <summary>
	/// The most sets of one exercise.
	/// </summary>
	public const int MaximumSets = 50;
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether the exercise is identified in exactly one way and every set fits its measure.
	/// </summary>
	/// <returns>Whether the exercise can be stored.</returns>
	public bool IsValid() =>
		string.IsNullOrWhiteSpace(Code) != string.IsNullOrWhiteSpace(Name)
		&& (Name is null || Name.Length <= MaximumNameLength)
		&& Sets is { Count: >= 1 and <= MaximumSets }
		&& Sets.All(set => set?.Fits(Measure) == true);
	#endregion
}
