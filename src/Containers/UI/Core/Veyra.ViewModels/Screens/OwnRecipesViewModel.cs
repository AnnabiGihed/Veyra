namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists, adds, changes, removes and logs the person's own recipes.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class OwnRecipesViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets the own recipes.
	/// </summary>
	public IReadOnlyList<RecipeRecordView> Recipes { get; private set; } = [];

	/// <summary>
	/// Gets the recipe being added or changed.
	/// </summary>
	public OwnRecipeForm Form { get; private set; } = new();

	/// <summary>
	/// Gets or sets the ingredient to look for.
	/// </summary>
	public string Term { get; set; } = string.Empty;

	/// <summary>
	/// Gets the ingredients found.
	/// </summary>
	public IReadOnlyList<IngredientSummaryView> Found { get; private set; } = [];

	/// <summary>
	/// Gets or sets the meal a logged serving counts for.
	/// </summary>
	public MealKind Meal { get; set; } = MealKind.Dinner;
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the name of a recipe in the current language.
	/// </summary>
	/// <param name="record">The recipe.</param>
	/// <returns>The recipe name in the person's language.</returns>
	public string NameOf(RecipeRecordView record)
	{
		ArgumentNullException.ThrowIfNull(record);
		return LocalizedNames.Read(record.Content.Name, Localizer.Language);
	}

	/// <summary>
	/// Puts a saved recipe in the form.
	/// </summary>
	/// <param name="record">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the form is filled.</returns>
	public async Task EditAsync(RecipeRecordView record, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(record);
		var view = await ReadAsync(Endpoints.Recipe(record.Id), cancellationToken).ConfigureAwait(false);
		var names = view?.Lines.DistinctBy(line => line.Ingredient.Id).ToDictionary(line => line.Ingredient.Id, line => line.Ingredient.Name);
		Form = OwnRecipeForm.From(record, Localizer.Language, names ?? []);
		Notify();
	}

	/// <summary>
	/// Empties the form for a new recipe.
	/// </summary>
	public void StartNew()
	{
		Form = new OwnRecipeForm();
		Found = [];
		Term = string.Empty;
		Notify();
	}

	/// <summary>
	/// Looks for ingredients.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the results are shown.</returns>
	public async Task SearchAsync(CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(Term))
		{
			return;
		}

		var result = await ChangeAsync(Endpoints.Ingredients(Term.Trim()), cancellationToken).ConfigureAwait(false);
		Found = result.Value?.Items ?? [];
		Notify();
	}

	/// <summary>
	/// Adds an ingredient to the recipe.
	/// </summary>
	/// <param name="ingredient">The ingredient found by the search.</param>
	public void AddLine(IngredientSummaryView ingredient)
	{
		ArgumentNullException.ThrowIfNull(ingredient);

		// One piece is what was just picked; a weight or volume would be a guess.
		Form.Lines.Add(new RecipeLineForm
		{
			IngredientId = ingredient.Id,
			Name = ingredient.Name,
			Unit = ingredient.Unit,
			Quantity = ingredient.Unit == MeasureUnit.Piece ? 1 : null,
		});
		Notify();
	}

	/// <summary>
	/// Takes an ingredient out of the recipe.
	/// </summary>
	/// <param name="line">The ingredient line to drop.</param>
	public void RemoveLine(RecipeLineForm line)
	{
		Form.Lines.Remove(line);
		Notify();
	}

	/// <summary>
	/// Saves the recipe in the form.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task SaveAsync(CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(Form.Name))
		{
			Say("Common.NameMissing", isProblem: true);
			return;
		}

		if (Form.Lines.Count == 0)
		{
			Say("Recipes.NoIngredient", isProblem: true);
			return;
		}

		if (!Form.IsComplete())
		{
			SayFillIn();
			return;
		}

		var request = Endpoints.SaveOwnRecipe(Form.Id, Form.ToRequest(Localizer.Language));
		if (await ApplyAsync(request, cancellationToken).ConfigureAwait(false))
		{
			StartNew();
		}
	}

	/// <summary>
	/// Removes an own recipe.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public Task RemoveAsync(Guid id, CancellationToken cancellationToken) => ApplyAsync(Endpoints.DeleteOwnRecipe(id), cancellationToken);

	/// <summary>
	/// Records one serving of a recipe, also without a connection.
	/// </summary>
	/// <param name="record">The recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task LogServingAsync(RecipeRecordView record, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(record);
		var isRecorded = await RecordAsync(
			OfflineActionKind.AddFood,
			NameOf(record),
			(id, at) => Endpoints.LogFood(new LogFoodRequest(id, at, FoodSource.Recipe, record.Id, 1, null, Meal, at, null, null, null)),
			cancellationToken).ConfigureAwait(false);
		if (isRecorded)
		{
			Say("Recipes.Logged", isProblem: false);
		}
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Recipes.Count > 0;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken) =>
		Recipes = (await ReadAsync(Endpoints.OwnRecipes(), cancellationToken).ConfigureAwait(false))?.Items ?? [];
	#endregion
}
