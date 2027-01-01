namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Edits what meals are proposed from. Allergies keep people safe, so a save that did not reach the server stays
///               reported until one does, together with the allergies the server still has.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class MealPreferencesViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Fields
	/// <summary>
	/// The names of the ingredients seen in searches, by identifier.
	/// </summary>
	private readonly Dictionary<Guid, string> names = [];

	/// <summary>
	/// The preferences as the server holds them.
	/// </summary>
	private MealPreferencesView? saved;
	#endregion

	#region Properties
	/// <summary>
	/// Gets what is being edited.
	/// </summary>
	public MealPreferencesForm Form { get; private set; } = new();

	/// <summary>
	/// Gets the allergies the server holds, which are the ones proposals respect.
	/// </summary>
	public IReadOnlyList<Allergen> SavedAllergies => saved?.Details.Allergies ?? [];

	/// <summary>
	/// Gets the allergies the server holds, as words.
	/// </summary>
	public string SavedAllergyList => SavedAllergies.Count == 0 ? Localizer["Common.None"] : string.Join(", ", SavedAllergies.Select(Localizer.Name));

	/// <summary>
	/// Gets a value indicating whether the last save did not reach the server.
	/// </summary>
	public bool IsSaveFailed { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the saved allergies hold one this version does not know.
	/// </summary>
	public bool HasUnknownAllergy => SavedAllergies.Any(allergen => !Enum.IsDefined(allergen));

	/// <summary>
	/// Gets a value indicating whether any saved value is unknown, so that saving would damage it.
	/// </summary>
	public bool IsLocked => saved is not null && ApiJson.HasUnknownValue(saved.Details);

	/// <summary>
	/// Gets or sets what to search for among the ingredients.
	/// </summary>
	public string SearchTerm { get; set; } = string.Empty;

	/// <summary>
	/// Gets the ingredients found by the last search.
	/// </summary>
	public IReadOnlyList<IngredientSummaryView> Found { get; private set; } = [];
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the name of a disliked ingredient.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <returns>Its name, or <see langword="null"/> when the catalogue no longer has it.</returns>
	public string? NameOf(Guid id) => names.GetValueOrDefault(id);

	/// <summary>
	/// Searches the ingredients to add to the dislikes.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the answer is in.</returns>
	public async Task SearchAsync(CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(Endpoints.Ingredients(SearchTerm.Trim()), cancellationToken).ConfigureAwait(false);
		Found = result.Value?.Items ?? [];
		Remember(Found);
		Notify();
	}

	/// <summary>
	/// Adds an ingredient to the dislikes; it counts after saving.
	/// </summary>
	/// <param name="ingredient">The ingredient found by the search.</param>
	public void Dislike(IngredientSummaryView ingredient)
	{
		ArgumentNullException.ThrowIfNull(ingredient);
		if (!Form.Dislikes.Contains(ingredient.Id))
		{
			Form.Dislikes = [.. Form.Dislikes, ingredient.Id];
			Notify();
		}
	}

	/// <summary>
	/// Takes an ingredient out of the dislikes; it counts after saving.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	public void Like(Guid id)
	{
		Form.Dislikes = Form.Dislikes.Where(other => other != id).ToList();
		Notify();
	}

	/// <summary>
	/// Saves the preferences.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether the server took the preferences.</returns>
	public async Task<bool> SaveAsync(CancellationToken cancellationToken)
	{
		if (saved is null)
		{
			return false;
		}

		var request = Endpoints.SaveMealPreferences(new SaveMealPreferencesRequest(Form.ToDetails(saved.Details), saved.Version));
		IsSaveFailed = !await ApplyAsync(request, cancellationToken).ConfigureAwait(false);
		if (!IsSaveFailed)
		{
			Say("Common.Saved", isProblem: false);
		}

		Notify();
		return !IsSaveFailed;
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var read = await ReadAsync(Endpoints.MealPreferences(), cancellationToken).ConfigureAwait(false);
		if (read is null)
		{
			return;
		}

		saved = read;
		Form = MealPreferencesForm.From(read.Details);
		foreach (var ids in read.Details.DislikedIngredientIds.Chunk(Endpoints.MaximumIngredientIds))
		{
			Remember(await ReadAsync(Endpoints.IngredientsById(ids), cancellationToken).ConfigureAwait(false) ?? []);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Keeps the names of ingredients, to show dislikes by name.
	/// </summary>
	/// <param name="ingredients">The ingredients seen.</param>
	private void Remember(IEnumerable<IngredientSummaryView> ingredients)
	{
		foreach (var ingredient in ingredients)
		{
			names[ingredient.Id] = ingredient.Name;
		}
	}
	#endregion
}
