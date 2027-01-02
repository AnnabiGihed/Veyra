namespace Veyra.Domain.Tests.Features.Activity;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies what a gym routine holds and when its planned sets count as changed.
/// </summary>
public sealed class GymRoutineTests
{
	#region Static Instances
	/// <summary>
	/// The moment the routine is saved first.
	/// </summary>
	private static readonly DateTimeOffset Created = new(2027, 1, 5, 12, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// The moment of the change.
	/// </summary>
	private static readonly DateTimeOffset Changed = Created.AddDays(7);

	/// <summary>
	/// A squat with two sets.
	/// </summary>
	private static readonly PlannedExercise Squat = new("back-squat", null, ExerciseMeasure.WeightAndReps, [new(5, 60), new(5, 60)], 120);

	/// <summary>
	/// A hold the person named.
	/// </summary>
	private static readonly PlannedExercise Hold = new(null, "Wall hold", ExerciseMeasure.Time, [new(Seconds: 45)], null);
	#endregion

	#region Content Tests
	/// <summary>
	/// Verifies that a routine trims its texts and leaves an empty note out.
	/// </summary>
	[Fact]
	public void Create_TextsWithSpaces_AreTrimmed()
	{
		var routine = GymRoutine.Create(AccountId.New(), new RoutineContent(" Legs ", "  ", [Squat, Hold]), Created).Value;

		Assert.Equal("Legs", routine.Name);
		Assert.Null(routine.Note);
		Assert.Equal("back-squat", routine.Exercises[0].Code);
		Assert.Equal("Wall hold", routine.Exercises[1].Name);
		Assert.All(routine.Exercises, exercise => Assert.Equal(Created, exercise.ChangedAtUtc));
	}

	/// <summary>
	/// Verifies that a routine outside the limits is refused.
	/// </summary>
	/// <param name="content">The refused content.</param>
	[Theory]
	[MemberData(nameof(RefusedContents))]
	public void Create_OutsideTheLimits_IsRefused(RoutineContent content)
	{
		var created = GymRoutine.Create(AccountId.New(), content, Created);

		Assert.True(created.IsFailure);
		Assert.Equal(ActivityErrors.RoutineInvalid, created.Error);
	}

	/// <summary>
	/// Verifies that the largest routine is accepted.
	/// </summary>
	[Fact]
	public void Create_AtTheLimits_IsAccepted()
	{
		var exercise = Squat with { Sets = [.. Enumerable.Repeat(new ExerciseSet(5, 60), 20)], RestSeconds = 600 };
		var content = new RoutineContent(new string('a', 80), new string('b', 500), [.. Enumerable.Repeat(exercise, 40)]);

		Assert.True(GymRoutine.Create(AccountId.New(), content, Created).IsSuccess);
	}
	#endregion

	#region Change Tests
	/// <summary>
	/// Verifies that another name, order or rest keeps the time the sets were planned.
	/// </summary>
	[Fact]
	public void Update_SameSets_KeepsTheirTime()
	{
		var routine = GymRoutine.Create(AccountId.New(), new RoutineContent("Legs", null, [Squat, Hold]), Created).Value;
		var version = routine.Version;

		var updated = routine.Update(new RoutineContent("Leg day", "Warm up", [Hold, Squat with { RestSeconds = 90, Sets = [new(5, 60), new(5, 60)] }]), Changed);

		Assert.True(updated.IsSuccess);
		Assert.Equal(version + 1, routine.Version);
		Assert.Equal(90, routine.Exercises[1].RestSeconds);
		Assert.All(routine.Exercises, exercise => Assert.Equal(Created, exercise.ChangedAtUtc));
	}

	/// <summary>
	/// Verifies that only the exercise whose sets changed gets a new time.
	/// </summary>
	[Fact]
	public void Update_OtherSets_ChangesOnlyThatExercise()
	{
		var routine = GymRoutine.Create(AccountId.New(), new RoutineContent("Legs", null, [Squat, Hold]), Created).Value;

		routine.Update(new RoutineContent("Legs", null, [Squat with { Sets = [new(5, 65), new(5, 60)] }, Hold]), Changed);

		Assert.Equal(Changed, routine.Exercises[0].ChangedAtUtc);
		Assert.Equal(Created, routine.Exercises[1].ChangedAtUtc);
	}

	/// <summary>
	/// Verifies that a refused change leaves the routine as it was.
	/// </summary>
	[Fact]
	public void Update_Refused_ChangesNothing()
	{
		var routine = GymRoutine.Create(AccountId.New(), new RoutineContent("Legs", null, [Squat]), Created).Value;
		var version = routine.Version;

		Assert.True(routine.Update(new RoutineContent("Arms", null, []), Changed).IsFailure);

		Assert.Equal("Legs", routine.Name);
		Assert.Equal(version, routine.Version);
	}
	#endregion

	#region Test Infrastructure
	/// <summary>
	/// Gives contents that are each wrong in one way.
	/// </summary>
	/// <returns>The contents.</returns>
	public static TheoryData<RoutineContent> RefusedContents() => new()
	{
		new RoutineContent(" ", null, [Squat]),
		new RoutineContent(new string('a', 81), null, [Squat]),
		new RoutineContent("Legs", new string('b', 501), [Squat]),
		new RoutineContent("Legs", null, []),
		new RoutineContent("Legs", null, [.. Enumerable.Repeat(Squat, 41)]),
		new RoutineContent("Legs", null, [null!]), // A client can send null, whatever the type says.
		new RoutineContent("Legs", null, [Squat with { Sets = [] }]),
		new RoutineContent("Legs", null, [Squat with { Sets = [.. Enumerable.Repeat(new ExerciseSet(5, 60), 21)] }]),
		new RoutineContent("Legs", null, [Squat with { Sets = [new(Seconds: 30)] }]),
		new RoutineContent("Legs", null, [Squat with { Name = "Both" }]),
		new RoutineContent("Legs", null, [Squat with { RestSeconds = 0 }]),
		new RoutineContent("Legs", null, [Squat with { RestSeconds = 601 }]),
	};
	#endregion
}
