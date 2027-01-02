namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.Shared.Tests.Fakes;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Screens;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that a person can make, change, copy, delete and start a gym routine.
/// </summary>
public sealed class GymRoutineTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// An exercise with weights.
	/// </summary>
	private static readonly ExerciseView Squat = new("back-squat", "Squat", BodyArea.Legs, ExerciseMeasure.WeightAndReps);

	/// <summary>
	/// A hold on time.
	/// </summary>
	private static readonly ExerciseView Plank = new("plank", "Plank", BodyArea.Core, ExerciseMeasure.Time);

	/// <summary>
	/// A saved routine with two exercises.
	/// </summary>
	private static readonly GymRoutineView Saved = new(
		new Guid("0193fd4c-3b2c-7b59-9f0f-2f2d8d9e7a11"),
		"Leg day",
		"Warm up first",
		[
			new RoutineExercise("back-squat", null, ExerciseMeasure.WeightAndReps, [new(8, 60), new(8, 60)], 90, new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.Zero)),
			new RoutineExercise("plank", null, ExerciseMeasure.Time, [new(Seconds: 45)], null, new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.Zero)),
		],
		3);
	#endregion

	#region Fields
	/// <summary>
	/// The phone's Back button.
	/// </summary>
	private readonly FakeBackButton back = new();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="GymRoutineTests"/> class with two exercises and one saved routine.
	/// </summary>
	public GymRoutineTests()
	{
		Services.AddSingleton<IBackButton>(back);
		UseFakes();
		Api.Answers[typeof(ExerciseListView)] = new ExerciseListView([Squat, Plank], [new WorkoutView("legs", "Full legs", ["back-squat"])]);
		Api.Answers[typeof(GymHistoryView)] = new GymHistoryView([], []);
		Api.Answers[typeof(IReadOnlyList<GymRoutineView>)] = new List<GymRoutineView> { Saved };
		Api.Answers[typeof(GymRoutineView)] = Saved;
	}
	#endregion

	#region Starting Tests
	/// <summary>
	/// A routine starts with its own sets and rest, and with the weights of a later workout.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Start_DoneSince_TakesLastWeights()
	{
		var last = new DoneExercise("back-squat", null, ExerciseMeasure.WeightAndReps, [new(6, 70)]);
		Api.Answers[typeof(GymHistoryView)] = new GymHistoryView([new LastExerciseView(new DateOnly(2026, 12, 27), last, new DateTimeOffset(2026, 12, 27, 18, 0, 0, TimeSpan.Zero))], []);
		var screen = Render<Gym>();

		await ClickAsync(screen, ".vy-routines .vy-exercise-choice");

		await screen.WaitForAssertionAsync(() => Assert.Equal(2, screen.FindAll(".vy-exercise").Count));
		Assert.Contains("8 reps × 70 kg", screen.Markup, StringComparison.Ordinal);
		Assert.Contains("0:45", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Ticking a set starts the rest the routine plans, which can be made longer and skipped; taking the tick back ends it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Mark_ExerciseWithRest_CountsRest()
	{
		var screen = Render<Gym>();
		await ClickAsync(screen, ".vy-routines .vy-exercise-choice");
		await ClickAsync(screen, "button.vy-finish-set");
		await screen.WaitForAssertionAsync(() => Assert.Contains("1:30", screen.Find(".vy-rest-bar").TextContent, StringComparison.Ordinal));

		await ClickAsync(screen, "button.vy-rest-longer");
		await screen.WaitForAssertionAsync(() => Assert.Contains("1:45", screen.Find(".vy-rest-bar").TextContent, StringComparison.Ordinal));

		await ClickAsync(screen, "button.vy-rest-end");
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll(".vy-rest-bar")));

		await ClickAsync(screen, "button.vy-finish-set");
		await ClickAsync(screen, "button.vy-set-done[aria-pressed=true]");
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll(".vy-rest-bar")));
	}

	/// <summary>
	/// A ready workout becomes a routine, which opens so that the person can change it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SaveReady_Tapped_CreatesRoutineAndOpensIt()
	{
		var screen = Render<Gym>();

		await ClickAsync(screen, ".vy-ready button.vy-save-routine");

		await screen.WaitForAssertionAsync(() => Assert.EndsWith($"activity/gym/routines/{Saved.Id}", Services.GetRequiredService<NavigationManager>().Uri, StringComparison.Ordinal));
		var request = Assert.IsType<GymRoutineRequest>(Assert.Single(Api.Bodies));
		Assert.Equal("Full legs", request.Name);
		Assert.Equal("back-squat", Assert.Single(request.Exercises).Code);
	}

	/// <summary>
	/// A past workout becomes a routine with the sets that were done.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SavePast_Tapped_KeepsDoneSets()
	{
		var done = new DoneExercise("back-squat", null, ExerciseMeasure.WeightAndReps, [new(5, 80), new(4, 85)]);
		Api.Answers[typeof(GymHistoryView)] = new GymHistoryView([], [new SessionView(Guid.NewGuid(), new DateOnly(2026, 12, 27), ActivityKind.Strength, 45, new DateTimeOffset(2026, 12, 27, 18, 0, 0, TimeSpan.Zero), MeasurementSource.Manual, null, null, false, null, false, [done])]);
		var screen = Render<Gym>();

		await ClickAsync(screen, ".vy-recent button.vy-save-routine");

		await screen.WaitForAssertionAsync(() => Assert.NotEmpty(Api.Bodies));
		Assert.Equal(done.Sets, Assert.Single(Assert.IsType<GymRoutineRequest>(Assert.Single(Api.Bodies)).Exercises).Sets);
	}
	#endregion

	#region Editing Tests
	/// <summary>
	/// A new routine offers saving once it has an exercise, needs a name before it is sent, and then returns to the gym.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Save_NewRoutine_ExplainsWhatIsMissingThenSends()
	{
		var screen = Render<GymRoutine>();
		await ClickAsync(screen, "button.vy-add-exercise");
		Assert.Empty(screen.FindAll("button.vy-save"));
		await ClickAsync(screen, ".vy-selection .vy-exercise-choice");
		await ClickAsync(screen, "button.vy-add-chosen");
		await ClickAsync(screen, "button.vy-save");
		await screen.WaitForAssertionAsync(() => Assert.Contains("Enter a name.", screen.Markup, StringComparison.Ordinal));
		Assert.Empty(Api.Bodies);

		await screen.InvokeAsync(() => screen.Find("input.vy-routine-name").ChangeAsync(" Mine "));
		await ClickAsync(screen, "button.vy-save");

		await screen.WaitForAssertionAsync(() => Assert.EndsWith("activity/gym", Services.GetRequiredService<NavigationManager>().Uri, StringComparison.Ordinal));
		Assert.Equal("Mine", Assert.IsType<GymRoutineRequest>(Assert.Single(Api.Bodies)).Name);
	}

	/// <summary>
	/// A changed routine is sent with the version it was read with, in its new order.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Save_ChangedRoutine_SendsVersionAndOrder()
	{
		var screen = RenderSaved();
		await ClickAsync(screen, "button.vy-open-exercise");
		await ClickAsync(screen, "button.vy-move-down");
		await ClickAsync(screen, "button.vy-save");

		await screen.WaitForAssertionAsync(() => Assert.NotEmpty(Api.Bodies));
		var update = Assert.IsType<UpdateGymRoutineRequest>(Assert.Single(Api.Bodies));
		Assert.Equal(Saved.Version, update.ExpectedVersion);
		Assert.Equal(["plank", "back-squat"], update.Routine.Exercises.Select(exercise => exercise.Code), StringComparer.Ordinal);
		Assert.Contains($"PUT activity/gym-routines/{Saved.Id}", Api.Calls, StringComparer.Ordinal);
	}

	/// <summary>
	/// A refused change stays on the screen with the reason.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Save_ChangedElsewhere_KeepsWhatWasTyped()
	{
		Api.ChangeFailure = new ApiError(409, "Activity.Routine.VersionMismatch", "Changed.");
		var screen = RenderSaved();
		await screen.WaitForElementAsync("input.vy-routine-name");
		await screen.InvokeAsync(() => screen.Find("input.vy-routine-name").ChangeAsync("New name"));
		await ClickAsync(screen, "button.vy-save");

		await screen.WaitForAssertionAsync(() => Assert.Contains("changed on another device", screen.Markup, StringComparison.Ordinal));
		Assert.Equal("New name", screen.Find("input.vy-routine-name").GetAttribute("value"));
	}

	/// <summary>
	/// The last set of an exercise stays, because a plan without sets cannot be saved; the exercise has its own button.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task RemoveSet_LastOne_IsNotOffered()
	{
		var screen = RenderSaved();
		await ClickAsync(screen, "button.vy-open-exercise");
		await ClickAsync(screen, "button.vy-remove-set");
		await screen.WaitForAssertionAsync(() => Assert.True(Assert.Single(screen.FindAll("button.vy-remove-set")).HasAttribute("disabled")));

		await ClickAsync(screen, "button.vy-remove-exercise");
		await screen.WaitForAssertionAsync(() => Assert.Equal("Plank", Assert.Single(screen.FindAll(".vy-exercise h2 strong")).TextContent));
	}

	/// <summary>
	/// Several exercises are chosen at once and added in the order they were tapped; a second tap takes one back.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Add_SeveralChosen_KeepsOrderOfTaps()
	{
		var screen = Render<GymRoutine>();
		await ClickAsync(screen, "button.vy-add-exercise");
		await ClickAsync(screen, ".vy-selection .vy-exercise-row:nth-child(1) .vy-exercise-choice");
		await ClickAsync(screen, ".vy-selection .vy-exercise-row:nth-child(2) .vy-exercise-choice");
		await ClickAsync(screen, ".vy-selection .vy-exercise-row:nth-child(1) .vy-exercise-choice");
		await ClickAsync(screen, ".vy-selection .vy-exercise-row:nth-child(1) .vy-exercise-choice");
		await screen.WaitForAssertionAsync(() => Assert.Equal(["2", "1"], screen.FindAll(".vy-tick").Select(tick => tick.TextContent), StringComparer.Ordinal));
		await ClickAsync(screen, "button.vy-add-chosen");

		await screen.WaitForAssertionAsync(() => Assert.Equal(["Squat", "Plank"], screen.FindAll(".vy-exercise h2 strong").Select(name => name.TextContent), StringComparer.Ordinal));
		Assert.Empty(screen.FindAll(".vy-selection"));
		Assert.Empty(screen.FindAll(".vy-plan"));
	}

	/// <summary>
	/// Back and Escape close the selection, stay on the routine and add nothing.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Add_BackOrEscape_AddsNothing()
	{
		var screen = Render<GymRoutine>();
		await ClickAsync(screen, "button.vy-add-exercise");
		await ClickAsync(screen, ".vy-selection .vy-exercise-choice");
		await screen.InvokeAsync(back.Press);
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll(".vy-selection")));

		await ClickAsync(screen, "button.vy-add-exercise");
		await screen.InvokeAsync(() => screen.Find(".vy-selection").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" }));
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll(".vy-selection")));
		Assert.Empty(screen.FindAll(".vy-exercise"));
		Assert.Equal(0, back.Answers);
	}

	/// <summary>
	/// A new routine can start from a ready workout, which also names it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task UseReady_NewRoutine_TakesExercisesAndName()
	{
		var screen = Render<GymRoutine>();
		await ClickAsync(screen, ".vy-from-ready button");
		await ClickAsync(screen, "button.vy-save");

		await screen.WaitForAssertionAsync(() => Assert.NotEmpty(Api.Bodies));
		var request = Assert.IsType<GymRoutineRequest>(Assert.Single(Api.Bodies));
		Assert.Equal("Full legs", request.Name);
		Assert.Equal("back-squat", Assert.Single(request.Exercises).Code);
	}

	/// <summary>
	/// A closed exercise shows its plan in one line, in which equal sets appear once.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Render_ClosedExercise_SummarizesPlan()
	{
		var screen = RenderSaved();

		var plan = await screen.WaitForElementAsync(".vy-open-exercise small");

		Assert.Equal("Sets: 2 \u00b7 8 reps × 60 kg \u00b7 Rest: 1:30", plan.TextContent);
	}

	/// <summary>
	/// A number typed in the first set also changes the equal sets after it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Change_FirstWeight_ChangesEqualSets()
	{
		var screen = RenderSaved();
		await ClickAsync(screen, "button.vy-open-exercise");
		await screen.InvokeAsync(() => screen.Find("input.vy-weight").ChangeAsync("62.5"));
		await ClickAsync(screen, "button.vy-save");

		await screen.WaitForAssertionAsync(() => Assert.NotEmpty(Api.Bodies));
		var update = Assert.IsType<UpdateGymRoutineRequest>(Assert.Single(Api.Bodies));
		Assert.All(update.Routine.Exercises[0].Sets, set => Assert.Equal(new ExerciseSet(8, 62.5m), set));
	}

	/// <summary>
	/// An empty number is explained when saving, and the exercise it belongs to opens.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Save_EmptyNumber_OpensItsExercise()
	{
		var screen = RenderSaved();
		await ClickAsync(screen, "button.vy-open-exercise");
		await screen.InvokeAsync(() => screen.Find("input.vy-reps").ChangeAsync(string.Empty));
		await ClickAsync(screen, "button.vy-open-exercise");
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll(".vy-plan")));
		await ClickAsync(screen, "button.vy-save");

		await screen.WaitForAssertionAsync(() => Assert.NotEmpty(screen.FindAll(".vy-plan-missing input[aria-invalid=true]")));
		Assert.Contains("not filled in completely", screen.Markup, StringComparison.Ordinal);
		Assert.Empty(Api.Bodies);
	}

	/// <summary>
	/// The note has a field only when there is one or the person asks for it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Note_None_AppearsWhenAsked()
	{
		var screen = Render<GymRoutine>();
		await screen.WaitForElementAsync("button.vy-add-note");
		Assert.Empty(screen.FindAll(".vy-routine-note"));
		await ClickAsync(screen, "button.vy-add-note");
		await screen.WaitForElementAsync(".vy-routine-note");
	}

	/// <summary>
	/// A routine takes as many exercises as the server accepts and says that the others were left out.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Add_MoreThanLimit_AddsWhatFits()
	{
		var model = Services.GetRequiredService<GymRoutineViewModel>();
		await model.LoadAsync(default);

		model.Add([.. Enumerable.Repeat(model.Chooser.Prepare(Plank), WorkoutDraft.MaximumExercises + 1)]);

		Assert.Equal(WorkoutDraft.MaximumExercises, model.Form?.Exercises.Count);
		Assert.True(model.IsProblem);
	}

	/// <summary>
	/// The open exercise stays open at its new place when it or its neighbour moves.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Move_OpenExercise_StaysOpen()
	{
		var model = Services.GetRequiredService<GymRoutineViewModel>();
		model.RoutineId = Saved.Id;
		await model.LoadAsync(default);
		model.Toggle(0);

		model.MoveDown(0);
		Assert.True(model.IsOpen(1));
		model.MoveDown(0);
		Assert.True(model.IsOpen(0));
	}

	/// <summary>
	/// A copy is a new routine with a name of its own, no longer than the server accepts.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Duplicate_LongName_StaysWithinLimit()
	{
		var screen = RenderSaved();
		await screen.WaitForElementAsync("input.vy-routine-name");
		await screen.InvokeAsync(() => screen.Find("input.vy-routine-name").ChangeAsync(new string('a', GymRoutineRequest.MaximumNameLength)));
		await ClickAsync(screen, "button.vy-duplicate");

		await screen.WaitForAssertionAsync(() => Assert.NotEmpty(Api.Bodies));
		Assert.Equal(GymRoutineRequest.MaximumNameLength, Assert.IsType<GymRoutineRequest>(Assert.Single(Api.Bodies)).Name.Length);
		Assert.Contains("POST activity/gym-routines", Api.Calls, StringComparer.Ordinal);
	}

	/// <summary>
	/// Deleting asks first, and a routine that is already gone counts as deleted.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Delete_AlreadyGone_ReturnsToGym()
	{
		Api.ChangeFailure = new ApiError(404, "Activity.Routine.NotFound", "Gone.");
		var screen = RenderSaved();
		await ClickAsync(screen, "button.vy-delete");
		await ClickAsync(screen, "button.vy-no");
		Assert.DoesNotContain(Api.Calls, call => call.StartsWith("DELETE", StringComparison.Ordinal));
		await ClickAsync(screen, "button.vy-delete");
		await ClickAsync(screen, "button.vy-yes");

		await screen.WaitForAssertionAsync(() => Assert.EndsWith("activity/gym", Services.GetRequiredService<NavigationManager>().Uri, StringComparison.Ordinal));
	}

	/// <summary>
	/// A delete that did not reach the server keeps the routine on the screen.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Delete_Offline_StaysOnScreen()
	{
		Api.ChangeFailure = ApiError.Unreachable();
		var model = Services.GetRequiredService<GymRoutineViewModel>();
		model.RoutineId = Saved.Id;
		await model.LoadAsync(default);

		Assert.False(await model.DeleteAsync(default));
		Assert.NotNull(model.Form);
		Assert.True(model.IsProblem);
	}

	/// <summary>
	/// A routine that no longer exists is not shown as an empty one.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Open_DeletedRoutine_SaysSo()
	{
		var screen = Render<GymRoutine>(parameters => parameters.Add(routine => routine.Id, Guid.NewGuid()));
		await screen.WaitForAssertionAsync(() => Assert.Contains("This routine no longer exists.", screen.Markup, StringComparison.Ordinal));
		Assert.Empty(screen.FindAll("button.vy-save"));
	}

	/// <summary>
	/// A list that cannot be read, or an old copy of it, does not prove that the routine is gone.
	/// </summary>
	/// <param name="hasCopy">Whether the phone holds a copy from before the routine was made.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task Open_ListNotRead_OffersRetry(bool hasCopy)
	{
		if (hasCopy)
		{
			await Services.GetRequiredService<IReadCache>().WriteAsync(Endpoints.GymRoutines().Path, Array.Empty<GymRoutineView>(), default);
		}

		Api.Failure = ApiError.Unreachable();
		var model = Services.GetRequiredService<GymRoutineViewModel>();
		model.RoutineId = Saved.Id;
		await model.LoadAsync(default);
		Assert.Equal(ScreenState.Failed, model.State);

		Api.Failure = null;
		await model.LoadAsync(default);
		Assert.Equal(ScreenState.Ready, model.State);
	}

	/// <summary>
	/// Leaving with unsaved changes asks first; Back answers the question with staying.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Leave_UnsavedChanges_AsksFirst()
	{
		var navigation = Services.GetRequiredService<NavigationManager>();
		var screen = RenderSaved();
		await ClickAsync(screen, "button.vy-open-exercise");
		await ClickAsync(screen, "button.vy-add-set");

		await screen.InvokeAsync(() => navigation.NavigateTo("water"));
		await screen.WaitForElementAsync("[role=alertdialog]");
		await screen.InvokeAsync(back.Press);
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll("[role=alertdialog]")));
		Assert.DoesNotContain("water", navigation.Uri, StringComparison.Ordinal);

		await screen.InvokeAsync(() => navigation.NavigateTo("water"));
		await ClickAsync(screen, "button.vy-leave");
		await screen.WaitForAssertionAsync(() => Assert.EndsWith("water", navigation.Uri, StringComparison.Ordinal));
	}

	/// <summary>
	/// Leaving a routine that was only looked at asks nothing.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Leave_NothingChanged_Leaves()
	{
		var navigation = Services.GetRequiredService<NavigationManager>();
		var screen = RenderSaved();
		await screen.WaitForElementAsync("button.vy-save");

		await screen.InvokeAsync(() => navigation.NavigateTo("water"));

		Assert.EndsWith("water", navigation.Uri, StringComparison.Ordinal);
		Assert.Empty(screen.FindAll("[role=alertdialog]"));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Opens the saved routine.
	/// </summary>
	/// <returns>The screen.</returns>
	private IRenderedComponent<GymRoutine> RenderSaved() => Render<GymRoutine>(parameters => parameters.Add(routine => routine.Id, Saved.Id));

	/// <summary>
	/// Waits for an element and clicks it.
	/// </summary>
	/// <typeparam name="TScreen">The kind of screen.</typeparam>
	/// <param name="screen">The screen.</param>
	/// <param name="selector">Finds the element.</param>
	/// <returns>A task that completes when the click was handled.</returns>
	private static async Task ClickAsync<TScreen>(IRenderedComponent<TScreen> screen, string selector)
		where TScreen : IComponent
	{
		await screen.WaitForElementAsync(selector).ConfigureAwait(false);
		await screen.InvokeAsync(() => screen.Find(selector).ClickAsync(new MouseEventArgs())).ConfigureAwait(false);
	}
	#endregion
}
