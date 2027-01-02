namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.Shared.Tests.Fakes;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Guides;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks how a person finds an exercise and reads how to do it.
/// </summary>
public sealed class ExercisesTests : AppContext
{
	#region Fields
	/// <summary>
	/// The phone's Back button.
	/// </summary>
	private readonly FakeBackButton back = new();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ExercisesTests"/> class with three exercises, one of which was done.
	/// </summary>
	public ExercisesTests()
	{
		Services.AddSingleton<IBackButton>(back);
		UseFakes();
		Api.Answers[typeof(ExerciseListView)] = new ExerciseListView(
			[
				new("barbell-bench-press", "Bench press", BodyArea.Chest, ExerciseMeasure.WeightAndReps),
				new("machine-chest-press", "Chest press machine", BodyArea.Chest, ExerciseMeasure.WeightAndReps),
				new("from-the-future", "Something new", BodyArea.Chest, ExerciseMeasure.Reps),
			],
			[]);
		var last = new DoneExercise("machine-chest-press", null, ExerciseMeasure.WeightAndReps, [new(12, 35)]);
		Api.Answers[typeof(GymHistoryView)] = new GymHistoryView([new LastExerciseView(new DateOnly(2026, 12, 27), last)], []);
	}
	#endregion

	#region Tests
	/// <summary>
	/// A guide shows both drawings, the steps, the muscles in words and on the body, and the last time.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Open_KnownExercise_ShowsWholeGuide()
	{
		var screen = Render<Exercises>();
		await OpenAsync(screen, "Chest press machine");

		var guide = screen.Find("[role=dialog]");
		Assert.Equal("Chest press machine", guide.GetAttribute("aria-label"));
		Assert.Equal(2, guide.QuerySelectorAll(".vy-drawing-moving i").Length);
		Assert.Equal(3, guide.QuerySelectorAll(".vy-guide-steps li").Length);
		Assert.NotEmpty(guide.QuerySelectorAll(".vy-body-map .vy-muscle-main"));
		Assert.Contains("12 reps × 35 kg", guide.TextContent, StringComparison.Ordinal);
	}

	/// <summary>
	/// Back and Escape close the guide and stay on the screen.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Close_BackOrEscape_StaysOnScreen()
	{
		var screen = Render<Exercises>();
		await OpenAsync(screen, "Bench press");
		await screen.InvokeAsync(back.Press);
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll("[role=dialog]")));
		Assert.Equal(0, back.Answers);

		await OpenAsync(screen, "Bench press");
		await screen.InvokeAsync(() => screen.Find("[role=dialog]").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" }));
		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll("[role=dialog]")));
	}

	/// <summary>
	/// An exercise this app does not know yet says that the guide is missing.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Open_ExerciseOfNewerServer_SaysGuideIsMissing()
	{
		var screen = Render<Exercises>();
		await OpenAsync(screen, "Something new");
		Assert.NotEmpty(screen.FindAll("[role=dialog] .vy-empty"));
		Assert.Empty(screen.FindAll("[role=dialog] .vy-guide-steps"));
	}

	/// <summary>
	/// The equipment narrows the list, and a list without a match says so.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Filter_Equipment_KeepsMatches()
	{
		var model = Services.GetRequiredService<ExercisesViewModel>();
		await model.LoadAsync(default);

		model.Chooser.Equipment = ExerciseEquipment.Barbell;
		Assert.Equal("barbell-bench-press", Assert.Single(model.Chooser.FindExercises()).Code);
		model.Chooser.Equipment = ExerciseEquipment.Kettlebell;
		Assert.Empty(model.Chooser.FindExercises());
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Opens the guide of an exercise.
	/// </summary>
	/// <param name="screen">The screen.</param>
	/// <param name="name">The name of the exercise.</param>
	/// <returns>A task that completes when the guide is open.</returns>
	private static async Task OpenAsync(IRenderedComponent<Exercises> screen, string name)
	{
		await screen.WaitForElementAsync(".vy-exercise-choice").ConfigureAwait(false);
		await screen.InvokeAsync(() => screen.FindAll(".vy-exercise-choice")
			.Single(choice => string.Equals(choice.QuerySelector("strong")?.TextContent, name, StringComparison.Ordinal))
			.ClickAsync(new MouseEventArgs())).ConfigureAwait(false);
		await screen.WaitForElementAsync("[role=dialog]").ConfigureAwait(false);
	}
	#endregion
}
