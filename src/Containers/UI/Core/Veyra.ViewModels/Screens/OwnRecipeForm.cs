namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the values of one own recipe while it is edited.
/// </summary>
public sealed class OwnRecipeForm
{
	#region Fields
	/// <summary>
	/// The saved values that the form does not show, kept as they were.
	/// </summary>
	private RecipeContent? saved;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the recipe being changed, or null for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	public int? Version { get; private init; }

	/// <summary>
	/// Gets or sets what the recipe is called.
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the cooking tradition.
	/// </summary>
	public Cuisine Cuisine { get; set; } = Cuisine.Other;

	/// <summary>
	/// Gets or sets the servings the amounts make.
	/// </summary>
	public int? Servings { get; set; }

	/// <summary>
	/// Gets or sets the meals it suits.
	/// </summary>
	public IEnumerable<MealKind> MealKinds { get; set; } = [MealKind.Dinner];

	/// <summary>
	/// Gets the ingredient amounts.
	/// </summary>
	public IList<RecipeLineForm> Lines { get; } = [];

	/// <summary>
	/// Gets or sets the preparation, one step per line.
	/// </summary>
	public string Steps { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the preparation minutes.
	/// </summary>
	public int? PrepMinutes { get; set; }

	/// <summary>
	/// Gets or sets the cooking minutes that need attention.
	/// </summary>
	public int? ActiveCookMinutes { get; set; }

	/// <summary>
	/// Gets or sets the cooking minutes that do not; a new recipe has none.
	/// </summary>
	public int? PassiveCookMinutes { get; set; } = 0;

	/// <summary>
	/// Gets or sets the minutes needed to clean up.
	/// </summary>
	public int? CleaningMinutes { get; set; }

	/// <summary>
	/// Gets or sets the equipment needed.
	/// </summary>
	public IEnumerable<Equipment> Equipment { get; set; } = [];
	#endregion

	#region Factory Methods
	/// <summary>
	/// Takes the values of a saved recipe.
	/// </summary>
	/// <param name="record">The recipe.</param>
	/// <param name="language">The language the texts are edited in.</param>
	/// <param name="names">The ingredient names that are known.</param>
	/// <returns>A form filled with the saved recipe and the names of its ingredients.</returns>
	public static OwnRecipeForm From(RecipeRecordView record, AppLanguage language, IReadOnlyDictionary<Guid, string> names)
	{
		ArgumentNullException.ThrowIfNull(record);
		ArgumentNullException.ThrowIfNull(names);
		var content = record.Content;
		var form = new OwnRecipeForm
		{
			Id = record.Id,
			Version = record.Version,
			saved = content,
			Name = LocalizedNames.Read(content.Name, language),
			Cuisine = content.Cuisine,
			Servings = content.Servings,
			MealKinds = content.MealKinds,
			Steps = string.Join('\n', content.Steps.Select(step => LocalizedNames.Read(step.Text, language))),
			PrepMinutes = content.PrepMinutes,
			ActiveCookMinutes = content.ActiveCookMinutes,
			PassiveCookMinutes = content.PassiveCookMinutes,
			CleaningMinutes = content.CleaningMinutes,
			Equipment = content.Equipment,
		};
		foreach (var line in content.Lines)
		{
			form.Lines.Add(new RecipeLineForm
			{
				IngredientId = line.IngredientId,
				Name = names.TryGetValue(line.IngredientId, out var name) ? name : "?",
				Unit = line.Unit,
				Quantity = line.Quantity,
				Saved = line,
			});
		}

		return form;
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether the servings, the minutes and every amount were filled in.
	/// </summary>
	/// <returns><see langword="true"/> when no number is missing.</returns>
	public bool IsComplete() =>
		Servings is not null && PrepMinutes is not null && ActiveCookMinutes is not null && PassiveCookMinutes is not null
			&& CleaningMinutes is not null && Lines.All(line => line.Quantity is not null);

	/// <summary>
	/// Builds the values the server takes.
	/// </summary>
	/// <param name="language">The language the texts were written in.</param>
	/// <returns>What the server stores for the recipe.</returns>
	/// <exception cref="InvalidOperationException">The form is not complete.</exception>
	public SaveRecipeRequest ToRequest(AppLanguage language)
	{
		if (!IsComplete())
		{
			throw new InvalidOperationException("A number of the recipe was not filled in.");
		}

		var lines = Lines
			.Select(line => new RecipeLine(
				line.IngredientId, line.Quantity.GetValueOrDefault(), line.Unit, line.Saved?.IsOptional ?? false, line.Saved?.SubstituteIds ?? []))
			.ToList();
		var steps = Steps
			.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Select((text, index) =>
			{
				var known = saved is not null && index < saved.Steps.Count ? saved.Steps[index] : null;
				return new RecipeStep(LocalizedNames.Write(known?.Text, text, language), known?.Minutes ?? 0, known?.IsActive ?? true);
			})
			.ToList();
		var content = new RecipeContent(
			LocalizedNames.Write(saved?.Name, Name.Trim(), language),
			Cuisine,
			Servings.GetValueOrDefault(),
			MealKinds.ToList(),
			lines,
			steps,
			Equipment.ToList(),
			PrepMinutes.GetValueOrDefault(),
			ActiveCookMinutes.GetValueOrDefault(),
			PassiveCookMinutes.GetValueOrDefault(),
			CleaningMinutes.GetValueOrDefault(),
			saved?.StorageRules ?? []);
		return new SaveRecipeRequest(content, Version);
	}
	#endregion
}
