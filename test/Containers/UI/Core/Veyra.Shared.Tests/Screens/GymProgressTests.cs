namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Components;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that a person starts a routine with one tap and can follow their progress in the gym.
/// </summary>
public sealed class GymProgressTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// The routine that was done last.
	/// </summary>
	private static readonly GymRoutineView Legs = Routine(new Guid("0193fd4c-3b2c-7b59-9f0f-2f2d8d9e7a11"), "Leg day", "back-squat");

	/// <summary>
	/// The routine whose turn it is.
	/// </summary>
	private static readonly GymRoutineView Push = Routine(new Guid("0193fd4c-3b2c-7b59-9f0f-2f2d8d9e7a12"), "Push day", "barbell-bench-press");
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="GymProgressTests"/> class with two routines and two visits.
	/// </summary>
	public GymProgressTests()
	{
		UseFakes();
		Api.Answers[typeof(ExerciseListView)] = new ExerciseListView([new ExerciseView("back-squat", "Squat", BodyArea.Legs, ExerciseMeasure.WeightAndReps)], []);
		Api.Answers[typeof(GymHistoryView)] = new GymHistoryView([new LastExerciseView(new DateOnly(2026, 12, 28), Squat(70))], []);
		Api.Answers[typeof(IReadOnlyList<GymRoutineView>)] = new List<GymRoutineView> { Legs, Push };
		Api.Answers[typeof(IReadOnlyList<SessionView>)] = new List<SessionView> { Session(new DateOnly(2026, 12, 28), 70), Session(new DateOnly(2026, 12, 21), 60) };
	}
	#endregion

	#region Starting Tests
	/// <summary>
	/// The card offers the routine whose turn it is first, and the others next to it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Card_TwoRoutines_OffersNextFirst()
	{
		var card = Render<GymCard>();

		await card.WaitForElementAsync("a.vy-start-next");

		Assert.Contains("Push day", card.Find("a.vy-start-next").TextContent, StringComparison.Ordinal);
		Assert.Equal($"activity/gym/start/{Push.Id}", card.Find("a.vy-start-next").GetAttribute("href"));
		Assert.Contains("Leg day", card.Find("a.vy-start-other").TextContent, StringComparison.Ordinal);
		Assert.Single(card.FindAll(".vy-trained"));
		Assert.Contains("Weeks in a row: 2", card.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Without a routine the card leads to making one.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Card_NoRoutine_OffersToMakeOne()
	{
		Api.Answers[typeof(IReadOnlyList<GymRoutineView>)] = new List<GymRoutineView>();
		var card = Render<GymCard>();

		await card.WaitForElementAsync("a.vy-first-routine");

		Assert.Empty(card.FindAll("a.vy-start-next"));
	}

	/// <summary>
	/// The demo has no workouts of its own, so the card stays away.
	/// </summary>
	[Fact]
	public void Card_Demo_ShowsNothing()
	{
		Sessions.State = SessionState.Demo;

		Assert.Empty(Render<GymCard>().Markup.Trim());
	}

	/// <summary>
	/// The start address begins the routine and is left at once, so that Back does not start it again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task StartAddress_Opened_StartsRoutine()
	{
		var navigation = Services.GetRequiredService<NavigationManager>();
		navigation.NavigateTo(Gym.StartPathOf(Legs.Id));
		var screen = Render<Gym>(parameters => parameters.Add(gym => gym.Routine, Legs.Id));

		await screen.WaitForElementAsync(".vy-exercise");

		await screen.WaitForAssertionAsync(() => Assert.EndsWith("/activity/gym", navigation.Uri, StringComparison.Ordinal));
		Assert.Contains("Sets done: 0 of 1", screen.Markup, StringComparison.Ordinal);
		Assert.Contains("70 kg", screen.Find(".vy-last-time").TextContent, StringComparison.Ordinal);
		var card = Render<GymCard>();
		await card.WaitForElementAsync("a.vy-continue");
	}

	/// <summary>
	/// A workout that is going on stays when another routine is asked for.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task StartAddress_WorkoutRunning_KeepsWorkout()
	{
		var first = Render<Gym>(parameters => parameters.Add(gym => gym.Routine, Legs.Id));
		await first.WaitForElementAsync(".vy-exercise");

		var second = Render<Gym>(parameters => parameters.Add(gym => gym.Routine, Push.Id));

		await second.WaitForAssertionAsync(() => Assert.Equal("Squat", second.Find(".vy-exercise h2").TextContent));
	}

	/// <summary>
	/// After a running workout is thrown away, the gym shows the week it did not read before.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Discard_StartedByAddress_ShowsWeek()
	{
		var screen = Render<Gym>(parameters => parameters.Add(gym => gym.Routine, Legs.Id));
		await ClickAsync(screen, "button.vy-discard");
		await ClickAsync(screen, "button.vy-yes");

		await screen.WaitForAssertionAsync(() => Assert.Single(screen.FindAll(".vy-this-week .vy-trained")));
	}

	/// <summary>
	/// A routine that was deleted meanwhile is explained.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task StartAddress_RoutineGone_Explains()
	{
		var screen = Render<Gym>(parameters => parameters.Add(gym => gym.Routine, Guid.NewGuid()));

		await screen.WaitForElementAsync("button.vy-start-routine");

		await screen.WaitForAssertionAsync(() => Assert.NotEmpty(screen.FindAll("[role=alert]")));
		Assert.Empty(screen.FindAll(".vy-exercise"));
	}

	/// <summary>
	/// The gym tells when each routine was last done and marks the next one.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Gym_TwoRoutines_MarksNext()
	{
		var screen = Render<Gym>();

		await screen.WaitForElementAsync(".vy-routine.vy-next");

		Assert.Contains("Push day", screen.Find(".vy-routine.vy-next").TextContent, StringComparison.Ordinal);
		Assert.Contains("Last done: Mon 28 Dec", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// After saving, the gym shows what was done and the new best.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Finish_MoreWeight_ShowsNewBest()
	{
		Api.Answers[typeof(IReadOnlyList<SessionView>)] = new List<SessionView> { Session(new DateOnly(2026, 12, 28), 60) };
		var screen = Render<Gym>(parameters => parameters.Add(gym => gym.Routine, Legs.Id));
		await ClickAsync(screen, "button.vy-all-done");
		await ClickAsync(screen, ".vy-presets .vy-preset");
		await ClickAsync(screen, "button.vy-finish");

		await screen.WaitForElementAsync(".vy-new-bests");

		Assert.Contains("8 reps × 70 kg", screen.Find(".vy-new-bests").TextContent, StringComparison.Ordinal);
		Assert.Contains("Workout number 2 of this week", screen.Find(".vy-result").TextContent, StringComparison.Ordinal);
		await ClickAsync(screen, "button.vy-close-result");
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll(".vy-result")));
	}
	#endregion

	#region Progress Tests
	/// <summary>
	/// The weeks show their totals and visits, and another bar shows another week.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Progress_BarChosen_ShowsThatWeek()
	{
		var screen = Render<GymProgress>();
		await screen.WaitForElementAsync(".vy-periods .vy-chart-bar");
		Assert.Equal(12, screen.FindAll(".vy-periods .vy-chart-bar").Count);
		Assert.Contains("Mon 28 Dec", screen.Find(".vy-visits").TextContent, StringComparison.Ordinal);
		Assert.Contains("Legs", screen.Find(".vy-areas").TextContent, StringComparison.Ordinal);

		await ClickAsync(screen, ".vy-periods .vy-chart-bar:nth-child(11)");

		await screen.WaitForAssertionAsync(() => Assert.Contains("Mon 21 Dec", screen.Find(".vy-visits").TextContent, StringComparison.Ordinal));
		Assert.Contains("8 reps × 60 kg", screen.Find(".vy-visits").TextContent, StringComparison.Ordinal);
	}

	/// <summary>
	/// Months add up the visits of a month in the chosen figure.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Progress_MonthsAndWeight_AddsUp()
	{
		var screen = Render<GymProgress>();
		await ClickAsync(screen, ".vy-spans .vy-preset:nth-child(2)");
		await ClickAsync(screen, ".vy-shown-figure .vy-preset:nth-child(4)");

		await screen.WaitForAssertionAsync(() => Assert.Contains("December 2026", screen.Find(".vy-chart-value").TextContent, StringComparison.Ordinal));
		Assert.Equal("1040", string.Concat(screen.Find(".vy-chart-value strong").TextContent.Where(char.IsAsciiDigit)));
	}

	/// <summary>
	/// An exercise opens to the best set of each visit.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Progress_ExerciseOpened_ShowsEachVisit()
	{
		var screen = Render<GymProgress>();
		await ClickAsync(screen, "button.vy-open-exercise");

		await screen.WaitForAssertionAsync(() => Assert.Equal(2, screen.FindAll(".vy-trend .vy-chart-bar").Count));
		await ClickAsync(screen, ".vy-trend .vy-chart-bar");

		await screen.WaitForAssertionAsync(() => Assert.Contains("60 kg", screen.Find(".vy-trend .vy-chart-value").TextContent, StringComparison.Ordinal));
	}

	/// <summary>
	/// Progress that was read once is there without a connection.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Progress_Offline_ShowsCopy()
	{
		var online = Render<GymProgress>();
		await online.WaitForElementAsync(".vy-periods");
		Api.Failure = ApiError.Unreachable();

		var offline = Render<GymProgress>();

		await offline.WaitForElementAsync(".vy-periods");
		Assert.Contains("Mon 28 Dec", offline.Find(".vy-visits").TextContent, StringComparison.Ordinal);
	}

	/// <summary>
	/// Workouts that cannot be read are not taken for workouts that were not done.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Log_Unreadable_MakesNoClaim()
	{
		Api.Answers.Remove(typeof(IReadOnlyList<SessionView>));
		var gym = Render<Gym>();
		var card = Render<GymCard>();
		var progress = Render<GymProgress>();

		await gym.WaitForElementAsync(".vy-this-week .vy-log-incomplete");
		await card.WaitForElementAsync(".vy-log-incomplete");
		await progress.WaitForElementAsync(".vy-log-incomplete");

		Assert.Empty(gym.FindAll(".vy-routine.vy-next"));
		Assert.NotEmpty(card.FindAll("a.vy-start-next"));
		Assert.DoesNotContain("first workout", progress.Markup, StringComparison.Ordinal);
		Assert.Empty(progress.FindAll(".vy-periods"));
	}

	/// <summary>
	/// When only a waiting workout is known, nothing is said about turns, last dates or totals.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Log_OnlyWaitingWorkoutKnown_MakesNoClaim()
	{
		Api.Answers.Remove(typeof(IReadOnlyList<SessionView>));
		var gym = await FinishLegsOfflineAsync();
		await gym.WaitForElementAsync(".vy-this-week .vy-log-incomplete");
		var card = Render<GymCard>();
		var progress = Render<GymProgress>();
		await card.WaitForElementAsync(".vy-log-incomplete");
		await progress.WaitForElementAsync(".vy-log-incomplete");

		Assert.DoesNotContain("Workout number", gym.Find(".vy-result").TextContent, StringComparison.Ordinal);
		Assert.Empty(gym.FindAll(".vy-routine.vy-next"));
		Assert.DoesNotContain("Last done", gym.Markup, StringComparison.Ordinal);
		Assert.Equal($"activity/gym/start/{Legs.Id}", card.Find("a.vy-start-next").GetAttribute("href"));
		Assert.Empty(progress.FindAll(".vy-panel"));
	}

	/// <summary>
	/// A workout that waits to be sent counts at once for the week and the summary.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Finish_Offline_CountsForWeek()
	{
		var screen = await FinishLegsOfflineAsync();

		await screen.WaitForAssertionAsync(() => Assert.Equal(2, screen.FindAll(".vy-this-week .vy-trained").Count));
		Assert.Contains("Workout number 2 of this week", screen.Find(".vy-result").TextContent, StringComparison.Ordinal);
	}

	/// <summary>
	/// Before the first workout the progress leads to the gym.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Progress_NoWorkout_LeadsToGym()
	{
		Api.Answers[typeof(IReadOnlyList<SessionView>)] = new List<SessionView>();
		var screen = Render<GymProgress>();

		await screen.WaitForElementAsync("a[href='activity/gym'].vy-button-link");

		Assert.Contains("Save your first workout", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// A long list of exercises is cut until the person asks for all.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Progress_ManyExercises_ShowsAllOnRequest()
	{
		var many = Enumerable.Range(1, 9).Select(number => new DoneExercise(null, $"Own {number}", ExerciseMeasure.Reps, [new ExerciseSet(10)]));
		Api.Answers[typeof(IReadOnlyList<SessionView>)] = new List<SessionView> { Session(new DateOnly(2026, 12, 28), 70) with { Exercises = [.. many] } };
		var screen = Render<GymProgress>();
		await screen.WaitForAssertionAsync(() => Assert.Equal(8, screen.FindAll(".vy-trend").Count));

		await ClickAsync(screen, "button.vy-show-all");

		await screen.WaitForAssertionAsync(() => Assert.Equal(9, screen.FindAll(".vy-trend").Count));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Starts the leg routine, does all its sets and saves the workout without a connection.
	/// </summary>
	/// <returns>The gym screen, with the workout waiting to be sent.</returns>
	private async Task<IRenderedComponent<Gym>> FinishLegsOfflineAsync()
	{
		Api.ChangeFailure = ApiError.Unreachable();
		var screen = Render<Gym>(parameters => parameters.Add(gym => gym.Routine, Legs.Id));
		await ClickAsync(screen, "button.vy-all-done").ConfigureAwait(false);
		await ClickAsync(screen, ".vy-presets .vy-preset").ConfigureAwait(false);
		await ClickAsync(screen, "button.vy-finish").ConfigureAwait(false);
		await screen.WaitForElementAsync(".vy-result").ConfigureAwait(false);
		return screen;
	}

	/// <summary>
	/// Builds a routine with one exercise.
	/// </summary>
	/// <param name="id">The identifier.</param>
	/// <param name="name">The name.</param>
	/// <param name="code">The exercise.</param>
	/// <returns>The routine.</returns>
	private static GymRoutineView Routine(Guid id, string name, string code) => new(
		id, name, null, [new RoutineExercise(code, null, ExerciseMeasure.WeightAndReps, [new(8, 70)], null, new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.Zero))], 1);

	/// <summary>
	/// Builds one set of eight squats.
	/// </summary>
	/// <param name="weight">The weight in kilograms.</param>
	/// <returns>The exercise.</returns>
	private static DoneExercise Squat(decimal weight) => new("back-squat", null, ExerciseMeasure.WeightAndReps, [new ExerciseSet(8, weight)]);

	/// <summary>
	/// Builds a stored workout with squats.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="weight">The weight in kilograms.</param>
	/// <returns>The workout.</returns>
	private static SessionView Session(DateOnly date, decimal weight) => new(
		Guid.NewGuid(), date, ActivityKind.Strength, 45, new DateTimeOffset(date, new TimeOnly(17, 0), TimeSpan.Zero), MeasurementSource.Manual, null, null, false, null, false, [Squat(weight)]);

	/// <summary>
	/// Waits for an element and clicks it.
	/// </summary>
	/// <typeparam name="TScreen">The screen.</typeparam>
	/// <param name="screen">The rendered screen.</param>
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
