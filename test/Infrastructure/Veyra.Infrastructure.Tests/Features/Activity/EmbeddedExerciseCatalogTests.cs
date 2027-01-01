namespace Veyra.Infrastructure.Tests.Features.Activity;

using Veyra.Domain.Features.Activity;
using Veyra.Infrastructure.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies the exercise list that ships with the server.
/// </summary>
public sealed class EmbeddedExerciseCatalogTests
{
	#region Constants
	/// <summary>
	/// The longest name that fits a row on a small phone.
	/// </summary>
	private const int LongestName = 60;
	#endregion

	#region Fields
	/// <summary>
	/// The list under test.
	/// </summary>
	private readonly EmbeddedExerciseCatalog catalog = new();
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that every exercise that was ever released is still there with the same measure, because stored sets refer to
	/// it. Add new exercises to the file; never remove a line.
	/// </summary>
	/// <returns>A task that completes when the list is compared.</returns>
	[Fact]
	public async Task Exercises_OnceReleased_StayWithTheirMeasure()
	{
		var path = Path.Combine(AppContext.BaseDirectory, "Features", "Activity", "released-exercises.txt");
		var released = await File.ReadAllLinesAsync(path);

		var current = catalog.Exercises.Select(exercise => $"{exercise.Code} {exercise.Measure}").ToHashSet(StringComparer.Ordinal);

		Assert.Equal(current.Count, released.Length);
		Assert.All(released, line => Assert.Contains(line, current));
	}

	/// <summary>
	/// Verifies that every exercise has a name in each language and known values, and that no name is listed twice.
	/// </summary>
	[Fact]
	public void Exercises_EveryLanguage_HaveADistinctName()
	{
		Assert.All(catalog.Exercises, exercise =>
		{
			Assert.True(exercise.Name.IsValid(LongestName), exercise.Code);
			Assert.False(string.IsNullOrWhiteSpace(exercise.Name.Fr) || string.IsNullOrWhiteSpace(exercise.Name.Nl), exercise.Code);
			Assert.True(Enum.IsDefined(exercise.Area) && Enum.IsDefined(exercise.Measure), exercise.Code);
		});
		Assert.Equal(catalog.Exercises.Count, catalog.Exercises.Select(exercise => exercise.Name.En).Distinct(StringComparer.OrdinalIgnoreCase).Count());
		Assert.Equal(catalog.Exercises.Count, catalog.Exercises.Select(exercise => exercise.Name.Fr).Distinct(StringComparer.OrdinalIgnoreCase).Count());
		Assert.Equal(catalog.Exercises.Count, catalog.Exercises.Select(exercise => exercise.Name.Nl).Distinct(StringComparer.OrdinalIgnoreCase).Count());
	}

	/// <summary>
	/// Verifies that every part of the body and every measure can be chosen, and that ready workouts use listed exercises.
	/// </summary>
	[Fact]
	public void Workouts_Exercises_AreInTheList()
	{
		Assert.Equal(Enum.GetValues<BodyArea>(), catalog.Exercises.Select(exercise => exercise.Area).Distinct().Order());
		Assert.Equal(Enum.GetValues<ExerciseMeasure>(), catalog.Exercises.Select(exercise => exercise.Measure).Distinct().Order());
		Assert.NotEmpty(catalog.Workouts);
		Assert.All(catalog.Workouts.SelectMany(workout => workout.Exercises), code => Assert.NotNull(catalog.Find(code)));
		Assert.Null(catalog.Find("moon-walk"));
	}
	#endregion
}
