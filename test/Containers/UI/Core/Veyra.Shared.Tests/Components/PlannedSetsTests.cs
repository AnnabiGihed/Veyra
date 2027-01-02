namespace Veyra.Shared.Tests.Components;

using Bunit;
using Veyra.Shared.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that the table of planned sets has the fields of each measure and turns typed numbers into a set.
/// </summary>
public sealed class PlannedSetsTests : AppContext
{
	#region Tests
	/// <summary>
	/// Each measure has its own fields, whose numbers end up in the set.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <param name="field">The class of the changed field.</param>
	/// <param name="typed">The typed number.</param>
	/// <param name="reps">The repetitions afterwards.</param>
	/// <param name="weight">The weight in kilograms afterwards.</param>
	/// <param name="seconds">The time in seconds afterwards.</param>
	/// <param name="meters">The distance in metres afterwards.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(ExerciseMeasure.WeightAndReps, "vy-weight", "42,5", 10, 42.5, null, null)]
	[InlineData(ExerciseMeasure.WeightAndReps, "vy-reps", "12", 12, 10.0, null, null)]
	[InlineData(ExerciseMeasure.Reps, "vy-weight", "5", 10, 5.0, null, null)]
	[InlineData(ExerciseMeasure.Reps, "vy-weight", "0", 10, null, null, null)]
	[InlineData(ExerciseMeasure.Time, "vy-minutes", "1", null, null, 90, null)]
	[InlineData(ExerciseMeasure.Time, "vy-seconds", "45", null, null, 45, null)]
	[InlineData(ExerciseMeasure.Time, "vy-seconds", "0", null, null, null, null)]
	[InlineData(ExerciseMeasure.DistanceAndTime, "vy-minutes", "28.5", null, null, 1710, null)]
	[InlineData(ExerciseMeasure.DistanceAndTime, "vy-kilometers", "2.5", null, null, 600, 2500)]
	[InlineData(ExerciseMeasure.DistanceAndTime, "vy-kilometers", "0", null, null, 600, null)]
	[InlineData(ExerciseMeasure.WeightAndDistance, "vy-meters", "40", null, 10.0, null, 40)]
	public async Task Change_Field_ChangesSet(ExerciseMeasure measure, string field, string typed, int? reps, double? weight, int? seconds, int? meters)
	{
		var changed = await TypeAsync(measure, field, typed);

		Assert.Equal(new ExerciseSet(reps, (decimal?)weight, seconds, meters), changed.Sets[0].Values);
	}

	/// <summary>
	/// A number far above every limit stays one the server refuses, in every field, instead of stopping the screen.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <param name="field">The class of the changed field.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(ExerciseMeasure.WeightAndReps, "vy-reps")]
	[InlineData(ExerciseMeasure.Time, "vy-minutes")]
	[InlineData(ExerciseMeasure.DistanceAndTime, "vy-kilometers")]
	public async Task Change_HugeNumber_IsRefusedLater(ExerciseMeasure measure, string field)
	{
		var changed = await TypeAsync(measure, field, new string('9', 28));

		Assert.False(changed.Sets[0].Values.Fits(measure));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Types a number in the first set of an exercise that was never done.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <param name="field">The class of the changed field.</param>
	/// <param name="typed">The typed number.</param>
	/// <returns>The changed exercise.</returns>
	private async Task<DraftExercise> TypeAsync(ExerciseMeasure measure, string field, string typed)
	{
		UseFakes();
		var changed = DraftExercise.Create("any", null, measure, null, null);
		var table = Render<PlannedSets>(parameters => parameters
			.Add(sets => sets.Exercise, changed)
			.Add(sets => sets.Name, "Any")
			.Add(sets => sets.Changed, exercise => changed = exercise));

		await table.InvokeAsync(() => table.Find($"input.{field}").ChangeAsync(typed)).ConfigureAwait(false);
		return changed;
	}
	#endregion
}
