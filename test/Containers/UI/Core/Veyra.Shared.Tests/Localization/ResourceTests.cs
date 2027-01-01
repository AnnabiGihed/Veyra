namespace Veyra.Shared.Tests.Localization;

using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Text.RegularExpressions;
using Veyra.Shared.Localization;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Privacy;
using Veyra.ViewModels.Screens;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that every text exists in English, French and Dutch, that Dutch addresses the person in one way, and that
///               the consent texts are complete and the version the server asks for.
/// </summary>
public sealed class ResourceTests
{
	#region Constants
	/// <summary>
	/// The assembly metadata in which the build stores the root of the repository.
	/// </summary>
	private const string RootKey = "RepositoryRoot";
	#endregion

	#region Static Instances
	/// <summary>
	/// The resource manager over the translated strings of the shared UI.
	/// </summary>
	private static readonly ResourceManager Resources = new("Veyra.Shared.Resources.Strings", typeof(Localizer).Assembly);

	/// <summary>
	/// Finds the keys written literally in code and markup.
	/// </summary>
	private static readonly Regex LiteralKey = new(
		"""(?:\bT\(|\bF\(|Words\[|Localizer\[|Localizer\.Format\(|Say\()"(?<key>[A-Za-z]+(?:\.[A-Za-z]+)+)"|"(?<key>Nav\.[A-Za-z]+)"|\? "(?<key>(?:Meals|Today|Settings|Alarms)\.[A-Za-z]+)" : "(?<other>[A-Za-z]+\.[A-Za-z]+)" """.TrimEnd(),
		RegexOptions.ExplicitCapture | RegexOptions.NonBacktracking,
		TimeSpan.FromSeconds(5));

	/// <summary>
	/// Finds the formal Dutch form of address. The "u" after a number of hours is the sign for hours.
	/// </summary>
	private static readonly Regex FormalDutch = new(
		@"\b(?:uw|uwe|uzelf)\b|(?<!\} )\bu\b",
		RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase,
		TimeSpan.FromSeconds(5));
	#endregion

	#region Resource Tests
	/// <summary>
	/// Verifies that the three languages have the same keys, each with a text.
	/// </summary>
	[Fact]
	public void Resources_AllLanguages_HaveSameKeys()
	{
		var english = Keys(CultureInfo.InvariantCulture);
		Assert.NotEmpty(english);
		Assert.Equal(english, Keys(CultureInfo.GetCultureInfo("fr")));
		Assert.Equal(english, Keys(CultureInfo.GetCultureInfo("nl")));
	}

	/// <summary>
	/// Verifies that the Dutch texts address the person in one way, the informal one.
	/// </summary>
	[Fact]
	public void Resources_Dutch_AddressThePersonInformally()
	{
		var dutch = CultureInfo.GetCultureInfo("nl");
		Assert.Equal([], Keys(dutch).Where(key => FormalDutch.IsMatch(Resources.GetString(key, dutch) ?? string.Empty)).ToList());
	}

	/// <summary>
	/// Verifies that the app carries the consent text the server asks for; with another version nobody could agree.
	/// </summary>
	[Fact]
	public void ConsentTexts_Version_MatchesTheServer()
	{
		var server = File.ReadAllText(Path.Combine(FindRoot(), "src", "Core", "Veyra.Domain", "Features", "Privacy", "PrivacySettings.cs"));
		Assert.Contains($"CurrentTextVersion = \"{ConsentTexts.Version}\";", server, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that the privacy notice names a contact address in every language and has no part left to fill in.
	/// </summary>
	/// <param name="language">The language of the notice.</param>
	[Theory]
	[InlineData(AppLanguage.English)]
	[InlineData(AppLanguage.French)]
	[InlineData(AppLanguage.Dutch)]
	public void PrivacyNotice_AnyLanguage_NamesAContactAddress(AppLanguage language)
	{
		var notice = ConsentTexts.PrivacyNotice(language);
		Assert.Matches(@"\S+@\S+\.\S+", notice);
		Assert.DoesNotContain("[", notice, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that every key used by the screens and view models exists.
	/// </summary>
	[Fact]
	public void Sources_LiteralKeys_Exist()
	{
		var english = Keys(CultureInfo.InvariantCulture).ToHashSet(StringComparer.Ordinal);
		var root = Path.Combine(FindRoot(), "src", "Containers", "UI", "Core");
		var used = Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
			.Where(path => (path.EndsWith(".cs", StringComparison.Ordinal) || path.EndsWith(".razor", StringComparison.Ordinal))
				&& !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
			.SelectMany(path => LiteralKey.Matches(File.ReadAllText(path)))
			.SelectMany(match => new[] { match.Groups["key"].Value, match.Groups["other"].Value })
			.Where(key => key.Length > 0)
			.Distinct(StringComparer.Ordinal)
			.ToList();
		Assert.True(used.Count > 100, $"Only {used.Count} keys found.");
		Assert.Equal([], used.Where(key => !english.Contains(key)).ToList());
	}

	/// <summary>
	/// Verifies that every reminder and feature says what it is for.
	/// </summary>
	[Fact]
	public void Explanations_RemindersAndFeatures_Exist()
	{
		var english = Keys(CultureInfo.InvariantCulture).ToHashSet(StringComparer.Ordinal);
		var explained = Enum.GetNames<ReminderCategory>().Select(name => $"ReminderNote.{name}")
			.Concat(Enum.GetNames<VeyraFeature>().Select(name => $"Feature.{name}"));
		Assert.Equal([], explained.Where(key => !english.Contains(key)).ToList());
	}

	/// <summary>
	/// Verifies that every value the screens name has a text.
	/// </summary>
	[Fact]
	public void Enumerations_ShownValues_HaveTexts()
	{
		Type[] shown =
		[
			typeof(AppLanguage), typeof(VeyraFeature), typeof(ConsentPurpose), typeof(ReminderCategory), typeof(DayDifferenceKind), typeof(ClockChange),
			typeof(PlanConflict), typeof(PlanReason), typeof(PlanSuggestionKind), typeof(RoutinePlacement), typeof(RoutineCategory), typeof(DayOverrideKind), typeof(BelgianHoliday), typeof(SleepSource), typeof(MealConstraint), typeof(ActivityAnchor), typeof(TripReason), typeof(AdjustmentReason), typeof(CheckInTopic), typeof(CheckInOutcome), typeof(GuidanceKind), typeof(GuidanceStatus), typeof(Allergen), typeof(DietTag), typeof(Cuisine), typeof(Equipment), typeof(WorkLocation), typeof(CommuteMode), typeof(MeasureUnit), typeof(QuantityUnit),
			typeof(MealKind), typeof(SlotState), typeof(Aisle), typeof(SalesChannel), typeof(StorageKind), typeof(ActivityKind), typeof(PauseReason), typeof(BodyArea), typeof(ExerciseMeasure), typeof(CommonGrocery), typeof(CommonRoutine),
			typeof(TargetOutcome), typeof(TargetReason), typeof(BmiClass), typeof(FormulaReference), typeof(ActivityLevel), typeof(HealthConcern),
			typeof(WeightGoalKind), typeof(DoseStatus), typeof(SupplementKind), typeof(SupplementOrigin),
			typeof(Veyra.ViewModels.Alarms.AlarmWarning), typeof(Veyra.ViewModels.Alarms.AlarmDeliveryStatus),
		];
		var english = Keys(CultureInfo.InvariantCulture).ToHashSet(StringComparer.Ordinal);
		var expected = shown.SelectMany(type => Enum.GetNames(type).Select(name => $"Enum.{type.Name}.{name}"))
			.Concat(Enum.GetNames<SignInFailure>().Where(name => !string.Equals(name, "None", StringComparison.Ordinal)).Select(name => $"SignIn.{name}"))
			.Concat([$"Outbox.{EnqueueOutcome.Full}", $"Outbox.{EnqueueOutcome.NotSignedIn}", $"Outbox.{EnqueueOutcome.NotStored}"]);
		Assert.Equal([], expected.Where(key => !english.Contains(key)).ToList());
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Keyses.
	/// </summary>
	/// <param name="culture">The language whose resource names are listed.</param>
	/// <returns>The names of the texts of that culture, sorted.</returns>
	private static List<string> Keys(CultureInfo culture)
	{
		var set = Resources.GetResourceSet(culture, createIfNotExists: true, tryParents: false);
		Assert.NotNull(set);
		return set.Cast<DictionaryEntry>()
			.Where(entry => !string.IsNullOrWhiteSpace(entry.Value as string))
			.Select(entry => (string)entry.Key)
			.Order(StringComparer.Ordinal)
			.ToList();
	}

	/// <summary>
	/// Reads the folder of the repository, which the build stores in the assembly.
	/// </summary>
	/// <returns>The folder.</returns>
	private static string FindRoot() => typeof(ResourceTests).Assembly
		.GetCustomAttributes<AssemblyMetadataAttribute>()
		.Single(attribute => string.Equals(attribute.Key, RootKey, StringComparison.Ordinal))
		.Value ?? throw new InvalidOperationException("The build stored no repository root.");
	#endregion
}
