namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks a gym workout from the first tap to the saved session.
/// </summary>
public sealed class GymTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// An exercise with weights.
	/// </summary>
	private static readonly ExerciseView Squat = new("squat", "Squat", BodyArea.Legs, ExerciseMeasure.WeightAndReps);

	/// <summary>
	/// An exercise with a distance, whose name has an accent.
	/// </summary>
	private static readonly ExerciseView Rowing = new("rowing", "Rameur élite", BodyArea.Cardio, ExerciseMeasure.DistanceAndTime);

	/// <summary>
	/// A hold on time.
	/// </summary>
	private static readonly ExerciseView Plank = new("plank", "Plank", BodyArea.Core, ExerciseMeasure.Time);
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="GymTests"/> class with three exercises and one ready workout.
	/// </summary>
	public GymTests()
	{
		UseFakes();
		Api.Answers[typeof(ExerciseListView)] = new ExerciseListView([Squat, Rowing, Plank], [new WorkoutView("legs", "Leg day", ["squat", "gone", "plank"])]);
		Api.Answers[typeof(GymHistoryView)] = new GymHistoryView([new LastExerciseView(new DateOnly(2026, 12, 27), Done(8, 60))], []);
	}
	#endregion

	#region Workout Tests
	/// <summary>
	/// A ready workout is filled in with the last weights, and only ticked sets are saved.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Finish_ReadyWorkout_SavesTickedSets()
	{
		var screen = Render<Gym>();
		await ClickAsync(screen, ".vy-ready .vy-exercise-choice");
		await screen.WaitForAssertionAsync(() => Assert.Equal(2, screen.FindAll(".vy-exercise").Count));
		Assert.Contains("8 reps × 60 kg", screen.Markup, StringComparison.Ordinal);
		await ClickAsync(screen, "button.vy-more");
		await ClickAsync(screen, "button.vy-finish-set");
		await ClickAsync(screen, ".vy-presets .vy-preset[aria-pressed=false]:nth-child(2)", last: true);
		await ClickAsync(screen, "button.vy-finish");

		await screen.WaitForAssertionAsync(() => Assert.Contains("Workout saved", screen.Markup, StringComparison.Ordinal));
		var saved = Assert.Single(Api.Calls, call => string.Equals(call, "POST activity/sessions", StringComparison.Ordinal));
		Assert.NotNull(saved);
		var body = Assert.IsType<System.Text.Json.JsonElement>(Assert.Single(Api.Bodies));
		Assert.Equal(45, body.GetProperty("minutes").GetInt32());
		var exercise = Assert.Single(body.GetProperty("exercises").EnumerateArray());
		Assert.Equal("squat", exercise.GetProperty("code").GetString());
		Assert.Equal(9, Assert.Single(exercise.GetProperty("sets").EnumerateArray()).GetProperty("reps").GetInt32());
		Assert.NotEmpty(screen.FindAll("button.vy-start-empty"));
	}

	/// <summary>
	/// A workout without a ticked set is not sent.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Finish_NothingTicked_Explains()
	{
		var screen = Render<Gym>();
		await ClickAsync(screen, ".vy-ready .vy-exercise-choice");
		await ClickAsync(screen, "button.vy-finish");
		await screen.WaitForAssertionAsync(() => Assert.Contains("Tick at least one set", screen.Markup, StringComparison.Ordinal));
		Assert.Empty(Api.Bodies);
	}

	/// <summary>
	/// A workout that is going on is there again after the screen was left.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Screen_OpenedAgain_ContinuesWorkout()
	{
		var first = Render<Gym>();
		await ClickAsync(first, ".vy-ready .vy-exercise-choice");
		await ClickAsync(first, "button.vy-all-done");
		await first.WaitForAssertionAsync(() => Assert.NotEmpty(first.FindAll(".vy-gym-set.vy-done")));
		var second = Render<Gym>();
		await second.WaitForAssertionAsync(() => Assert.NotEmpty(second.FindAll(".vy-gym-set.vy-done")));
	}

	/// <summary>
	/// A workout that waits to be sent can be repeated at once.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Finish_Offline_OffersRepeat()
	{
		Api.ChangeFailure = ApiError.Unreachable();
		var screen = Render<Gym>();
		await ClickAsync(screen, ".vy-ready .vy-exercise-choice");
		await ClickAsync(screen, "button.vy-all-done");
		await ClickAsync(screen, ".vy-presets .vy-preset[aria-pressed=false]:nth-child(2)", last: true);
		await ClickAsync(screen, "button.vy-finish");
		await ClickAsync(screen, ".vy-recent .vy-exercise-choice");
		await screen.WaitForAssertionAsync(() => Assert.Contains("8 reps × 60 kg", screen.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// Throwing a workout away asks first.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Discard_Confirmed_RemovesWorkout()
	{
		var screen = Render<Gym>();
		await ClickAsync(screen, "button.vy-start-empty");
		await ClickAsync(screen, "button.vy-discard");
		await ClickAsync(screen, "button.vy-no");
		await ClickAsync(screen, "button.vy-discard");
		await ClickAsync(screen, "button.vy-yes");
		await screen.WaitForAssertionAsync(() => Assert.NotEmpty(screen.FindAll("button.vy-start-empty")));
	}

	/// <summary>
	/// A workout that is waiting and already in the history is offered once.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Finish_AnswerLost_OffersWorkoutOnce()
	{
		Api.ChangeFailure = ApiError.Unreachable();
		var model = Services.GetRequiredService<GymViewModel>();
		await model.LoadAsync(default);
		await model.StartReadyAsync(model.Workouts[0], default);
		await model.ChangeAsync(0, exercise => exercise.MarkAll(), default);
		model.Minutes = 45;
		await model.FinishAsync(default);
		var start = Assert.Single(model.Recent).StartedAtUtc;
		Assert.Equal(0, start.Ticks % TimeSpan.TicksPerSecond);
		Api.Answers[typeof(GymHistoryView)] = new GymHistoryView([], [new SessionView(Guid.NewGuid(), new DateOnly(2026, 12, 29), ActivityKind.Strength, 45, start, MeasurementSource.Manual, null, null, false, null, false, [Done(8, 60)])]);
		await model.LoadAsync(default);
		Assert.Single(model.Recent);
	}
	#endregion

	#region Refusal Tests
	/// <summary>
	/// A duration the server refuses is explained before anything is sent.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Finish_WithoutDuration_AsksForIt()
	{
		var screen = Render<Gym>();
		await ClickAsync(screen, ".vy-ready .vy-exercise-choice");
		await ClickAsync(screen, "button.vy-all-done");
		await ClickAsync(screen, "button.vy-finish");
		await screen.WaitForAssertionAsync(() => Assert.Contains("from 5 to 300 minutes", screen.Markup, StringComparison.Ordinal));
		Assert.Empty(Api.Bodies);
	}

	/// <summary>
	/// A ticked set that was emptied afterwards is not sent.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Finish_EmptiedSet_Explains()
	{
		var screen = Render<Gym>();
		await ClickAsync(screen, ".vy-ready .vy-exercise-choice");
		await ClickAsync(screen, "button.vy-finish-set");
		await ClickAsync(screen, "button.vy-set-text");
		await screen.InvokeAsync(() => screen.Find(".vy-reps input").ChangeAsync(string.Empty));
		await ClickAsync(screen, "button.vy-finish");
		await screen.WaitForAssertionAsync(() => Assert.Contains("not filled in completely", screen.Markup, StringComparison.Ordinal));
		Assert.Empty(Api.Bodies);
	}

	/// <summary>
	/// A workout takes no more exercises than the server accepts.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Add_MoreThanLimit_Explains()
	{
		var model = Services.GetRequiredService<GymViewModel>();
		await model.LoadAsync(default);
		await model.StartEmptyAsync(default);
		await model.AddAsync([.. Enumerable.Repeat(model.Chooser.Prepare(Plank), WorkoutDraft.MaximumExercises + 1)], default);

		Assert.Equal(WorkoutDraft.MaximumExercises, model.Draft?.Exercises.Count);
		Assert.Equal("A workout holds at most 40 exercises.", model.Message);
	}
	#endregion

	#region Exercise Tests
	/// <summary>
	/// A search looks through every part of the body and does not need accents.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Search_WithoutAccent_FindsExercise()
	{
		var screen = Render<Gym>();
		await ClickAsync(screen, "button.vy-start-empty");
		await ClickAsync(screen, "button.vy-add-exercise");
		await screen.WaitForElementAsync("input.vy-exercise-search");
		await screen.InvokeAsync(() => screen.Find("input.vy-exercise-search").InputAsync("elite"));
		await ClickAsync(screen, ".vy-selection .vy-exercise-choice");
		await ClickAsync(screen, "button.vy-add-chosen");
		await screen.WaitForAssertionAsync(() => Assert.Contains("10:00", screen.Markup, StringComparison.Ordinal));
		Assert.NotEmpty(screen.FindAll(".vy-kilometers"));
	}

	/// <summary>
	/// An exercise that is not listed gets a name and a measure of its own.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task AddOwn_WithName_ShowsExercise()
	{
		var screen = Render<Gym>();
		await ClickAsync(screen, "button.vy-start-empty");
		await ClickAsync(screen, "button.vy-add-exercise");
		await screen.WaitForAssertionAsync(() => Assert.True(screen.Find("button.vy-add-own").HasAttribute("disabled")));
		await screen.InvokeAsync(() => screen.Find("input.vy-own-name").InputAsync("Tyre flip"));
		await ClickAsync(screen, "button.vy-add-own");
		await screen.WaitForAssertionAsync(() => Assert.Equal("Tyre flip", screen.Find(".vy-exercise h2").TextContent));
		Assert.NotEmpty(screen.FindAll(".vy-weight"));
		await ClickAsync(screen, "button.vy-remove-exercise");
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll(".vy-exercise")));
	}

	/// <summary>
	/// A hold is typed in minutes and seconds, and nothing at all cannot be ticked.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Hold_MinutesAndSeconds_AreOneTime()
	{
		var screen = Render<Gym>();
		await ClickAsync(screen, "button.vy-start-empty");
		await ClickAsync(screen, "button.vy-add-exercise");
		await screen.WaitForElementAsync("input.vy-exercise-search");
		await screen.InvokeAsync(() => screen.Find("input.vy-exercise-search").InputAsync("plank"));
		await ClickAsync(screen, ".vy-selection .vy-exercise-choice");
		await ClickAsync(screen, "button.vy-add-chosen");
		await ClickAsync(screen, ".vy-minutes .vy-more");
		await screen.WaitForAssertionAsync(() => Assert.Contains("1:30", screen.Find(".vy-set-text strong").TextContent, StringComparison.Ordinal));
		await ClickAsync(screen, ".vy-minutes .vy-less");
		await screen.InvokeAsync(() => screen.Find(".vy-seconds input").ChangeAsync("0"));
		await screen.WaitForAssertionAsync(() => Assert.True(screen.Find("button.vy-finish-set").HasAttribute("disabled")));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the squat as it was done.
	/// </summary>
	/// <param name="reps">The repetitions.</param>
	/// <param name="weight">The weight in kilograms.</param>
	/// <returns>The exercise.</returns>
	private static DoneExercise Done(int reps, decimal weight) => new("squat", null, ExerciseMeasure.WeightAndReps, [new ExerciseSet(reps, weight)]);

	/// <summary>
	/// Waits for an element and clicks it.
	/// </summary>
	/// <param name="screen">The screen.</param>
	/// <param name="selector">Finds the element.</param>
	/// <param name="last">Whether the last match is meant.</param>
	/// <returns>A task that completes when the check is done.</returns>
	private static async Task ClickAsync(IRenderedComponent<Gym> screen, string selector, bool last = false)
	{
		await screen.WaitForElementAsync(selector).ConfigureAwait(false);
		await screen.InvokeAsync(() => (last ? screen.FindAll(selector)[^1] : screen.Find(selector)).ClickAsync(new MouseEventArgs())).ConfigureAwait(false);
	}
	#endregion
}
