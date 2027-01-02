namespace Veyra.ViewModels.Guides;

using System.Text.Json;
using System.Text.Json.Serialization;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Reads the exercise guides built into the app, so that they work in a gym without a connection.
/// </summary>
public sealed class ExerciseGuides
{
	#region Constants
	/// <summary>
	/// The start of the names of the embedded files.
	/// </summary>
	private const string ResourcePrefix = "Veyra.ViewModels.Guides.";
	#endregion

	#region Static Instances
	/// <summary>
	/// The way the files are written.
	/// </summary>
	private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
	#endregion

	#region Fields
	/// <summary>
	/// The facts by code.
	/// </summary>
	private readonly Lazy<Dictionary<string, ExerciseFacts>> facts =
		new(() => Read<ExerciseFacts>("exercise-facts.json").ToDictionary(row => row.Code, StringComparer.Ordinal));

	/// <summary>
	/// The explanations by code for each language. Only the languages that are shown are read.
	/// </summary>
	private readonly Dictionary<AppLanguage, Lazy<Dictionary<string, ExerciseText>>> texts = new()
	{
		[AppLanguage.English] = Texts("en"),
		[AppLanguage.French] = Texts("fr"),
		[AppLanguage.Dutch] = Texts("nl"),
	};
	#endregion

	#region Public Methods
	/// <summary>
	/// Finds the facts about an exercise.
	/// </summary>
	/// <param name="code">The identifier in the list, or <see langword="null"/> for an exercise of the person.</param>
	/// <returns>The facts, or <see langword="null"/> when this version does not know the exercise.</returns>
	public ExerciseFacts? FindFacts(string? code) => code is null ? null : facts.Value.GetValueOrDefault(code);

	/// <summary>
	/// Finds the explanation of an exercise.
	/// </summary>
	/// <param name="code">The identifier in the list.</param>
	/// <param name="language">The language of the app.</param>
	/// <returns>The explanation, or <see langword="null"/> when this version does not know the exercise.</returns>
	public ExerciseText? FindText(string code, AppLanguage language) => texts[language].Value.GetValueOrDefault(code);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Prepares the explanations of one language.
	/// </summary>
	/// <param name="language">The two letters in the file name.</param>
	/// <returns>The explanations, read at first use.</returns>
	private static Lazy<Dictionary<string, ExerciseText>> Texts(string language) =>
		new(() => Read<ExerciseText>($"exercise-texts.{language}.json").ToDictionary(row => row.Code, StringComparer.Ordinal));

	/// <summary>
	/// Reads an embedded file.
	/// </summary>
	/// <typeparam name="T">The type of its rows.</typeparam>
	/// <param name="file">The name of the file.</param>
	/// <returns>The rows.</returns>
	/// <exception cref="InvalidOperationException">The file is missing or empty.</exception>
	private static List<T> Read<T>(string file)
	{
		using var stream = typeof(ExerciseGuides).Assembly.GetManifestResourceStream(ResourcePrefix + file)
			?? throw new InvalidOperationException($"The embedded file {file} is missing.");
		return JsonSerializer.Deserialize<List<T>>(stream, Options) ?? throw new InvalidOperationException($"The embedded file {file} is empty.");
	}
	#endregion
}
