namespace Veyra.Domain.Features.Activity;

using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One stored exercise of a gym routine. It remembers when its sets were planned, so that a weight lifted after
///               that can replace the planned one.
/// </summary>
/// <param name="Code">The stable code in the exercise list, or null for an own exercise.</param>
/// <param name="Name">The name the person gave, or null for an exercise from the list.</param>
/// <param name="Measure">What its sets count.</param>
/// <param name="Sets">The planned sets, in order.</param>
/// <param name="RestSeconds">The rest after each set in seconds, or null for none.</param>
/// <param name="ChangedAtUtc">When the sets or their measure last changed.</param>
public sealed record RoutineExercise(
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Code,
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Name,
	ExerciseMeasure Measure,
	IReadOnlyList<ExerciseSet> Sets,
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? RestSeconds,
	DateTimeOffset ChangedAtUtc)
{
	#region Public Methods
	/// <summary>
	/// Tells whether a planned exercise asks for the same sets. Another rest time does not make it a different plan.
	/// </summary>
	/// <param name="planned">The planned exercise.</param>
	/// <returns>Whether its sets were planned before.</returns>
	public bool HasSamePlan(PlannedExercise planned)
	{
		ArgumentNullException.ThrowIfNull(planned);
		return string.Equals(Code, planned.Code, StringComparison.Ordinal)
			&& string.Equals(Name, planned.Name, StringComparison.Ordinal)
			&& Measure == planned.Measure
			&& Sets.SequenceEqual(planned.Sets);
	}
	#endregion
}
