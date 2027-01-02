namespace Veyra.Shared.Tests.Guides;

using System.Text.Json;
using System.Text.RegularExpressions;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that every exercise the server lists has a complete guide in the app, in three languages, and that its
///               drawings are there.
/// </summary>
public sealed class ExerciseGuidesTests
{
	#region Constants
	/// <summary>
	/// How many steps every guide has.
	/// </summary>
	private const int StepCount = 3;
	#endregion

	#region Static Instances
	/// <summary>
	/// The exercises for which no open drawing exists. They show a symbol, and the guide still has its text and body map.
	/// </summary>
	private static readonly string[] WithoutDrawing =
	[
		"incline-machine-press", "svend-press", "external-rotation", "handstand-hold", "assisted-dip", "machine-crunch",
		"torso-rotation-machine", "machine-back-extension", "sit-up", "single-leg-press", "stiff-leg-deadlift", "machine-hip-thrust",
		"box-jump", "power-clean", "clean-and-jerk", "snatch", "thruster", "kettlebell-clean-press",
		"kettlebell-snatch", "turkish-get-up", "wall-ball", "medicine-ball-slam", "muscle-up", "tire-flip",
		"sled-push", "sled-pull", "sandbag-carry", "recumbent-bike", "spin-bike", "track-run",
		"pool-laps", "arm-ergometer", "spinning-class", "aerobics-class", "step-class", "dance-class",
		"boxing-bag", "hiit-class", "circuit-training", "body-pump-class", "stretching", "foam-rolling",
		"yoga-class", "pilates-class", "warm-up", "cool-down", "balance-board", "shoulder-dislocate",
	];

	/// <summary>
	/// The codes of the exercises the server lists.
	/// </summary>
	private static readonly string[] Codes = ReadCodes();

	/// <summary>
	/// The guides of the app.
	/// </summary>
	private static readonly ExerciseGuides Guides = new();

	/// <summary>
	/// Finds the formal Dutch form of address.
	/// </summary>
	private static readonly Regex FormalDutch = new(@"\b(?:uw|uwe|uzelf|u)\b", RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(5));
	#endregion

	#region Text Tests
	/// <summary>
	/// Verifies that every exercise is explained completely in each language.
	/// </summary>
	/// <param name="language">The language.</param>
	[Theory]
	[InlineData(AppLanguage.English)]
	[InlineData(AppLanguage.French)]
	[InlineData(AppLanguage.Dutch)]
	public void FindText_EveryListedExercise_IsComplete(AppLanguage language) => Assert.All(Codes, code =>
	{
		var text = Guides.FindText(code, language);
		Assert.NotNull(text);
		Assert.Equal(StepCount, text.Steps.Count);
		Assert.All([text.What, text.Tip, .. text.Steps], sentence => Assert.EndsWith(".", sentence, StringComparison.Ordinal));
	});

	/// <summary>
	/// Verifies that the Dutch guides address the person informally, as the rest of the app does.
	/// </summary>
	[Fact]
	public void FindText_Dutch_AddressesThePersonInformally() => Assert.DoesNotContain(Codes, code =>
		Guides.FindText(code, AppLanguage.Dutch) is { } text && FormalDutch.IsMatch(string.Join(' ', [text.What, text.Tip, .. text.Steps])));

	/// <summary>
	/// Verifies that an exercise a newer server added has no guide instead of a failure.
	/// </summary>
	[Fact]
	public void FindText_ExerciseOfNewerServer_IsNothing()
	{
		Assert.Null(Guides.FindText("from-the-future", AppLanguage.English));
		Assert.Null(Guides.FindFacts("from-the-future"));
		Assert.Null(Guides.FindFacts(null));
	}
	#endregion

	#region Fact Tests
	/// <summary>
	/// Verifies that no muscle is named twice for an exercise.
	/// </summary>
	[Fact]
	public void FindFacts_EveryListedExercise_NamesMusclesOnce() => Assert.All(Codes, code =>
	{
		var facts = Guides.FindFacts(code);
		Assert.NotNull(facts);
		Muscle[] muscles = [.. facts.Main, .. facts.Supporting];
		Assert.Equal(muscles.Distinct(), muscles);
	});

	/// <summary>
	/// Verifies that both drawings of an exercise are in the app, and that only the known exercises have none.
	/// </summary>
	[Fact]
	public void FindFacts_Drawing_HasBothFilesOrIsKnownToBeMissing()
	{
		var folder = Path.Combine(RepositoryRoot.Find(), "src/Containers/UI/Core/Veyra.Shared/wwwroot/drawings");
		var drawn = Codes.ToLookup(code => Guides.FindFacts(code)?.Drawing is not null);
		Assert.Equal(WithoutDrawing, drawn[false], StringComparer.Ordinal);

		var expected = drawn[true].Select(code => Guides.FindFacts(code)?.Drawing).Distinct(StringComparer.Ordinal)
			.SelectMany(name => new[] { $"{name}-1.svg", $"{name}-2.svg" })
			.Order(StringComparer.Ordinal);
		Assert.Equal(expected, Directory.EnumerateFiles(folder).Select(Path.GetFileName).Order(StringComparer.Ordinal), StringComparer.Ordinal);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the codes from the list the server serves.
	/// </summary>
	/// <returns>The codes, in the order of the list.</returns>
	private static string[] ReadCodes()
	{
		var path = Path.Combine(RepositoryRoot.Find(), "src/Infrastructure/Veyra.Infrastructure/Features/Activity/exercises.json");
		using var document = JsonDocument.Parse(File.ReadAllText(path));
		return [.. document.RootElement.GetProperty("exercises").EnumerateArray().Select(exercise => exercise.GetProperty("code").GetString() ?? string.Empty)];
	}
	#endregion
}
