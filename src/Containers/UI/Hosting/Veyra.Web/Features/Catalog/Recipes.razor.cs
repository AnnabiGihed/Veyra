namespace Veyra.Web.Features.Catalog;

using System.Globalization;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff create, change, publish and withdraw recipes and see the nutrition that the API computed for a
///               published one.
/// </summary>
public partial class Recipes
{
	#region Fields
	/// <summary>
	/// The ingredients the lines can choose from.
	/// </summary>
	private IngredientDirectory directory = default!; // Set in OnInitialized, before the first render.
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the edited recipe, or nothing while the list shows.
	/// </summary>
	private RecipeForm? Form { get; set; }

	/// <summary>
	/// Gets or sets the computed values of the published content, or nothing.
	/// </summary>
	private PublishedRecipeView? Published { get; set; }

	/// <inheritdoc />
	protected override string Resource => "admin/catalog/recipes";
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnInitialized() => directory = new IngredientDirectory(Api);
	#endregion

	#region Event Handlers
	/// <summary>
	/// Opens an empty form.
	/// </summary>
	/// <returns>A task that completes when the form shows.</returns>
	private Task CreateAsync() => OpenAsync(new RecipeForm());

	/// <summary>
	/// Opens the form of a stored recipe, with its current version.
	/// </summary>
	/// <param name="id">The recipe.</param>
	/// <returns>A task that completes when the form shows.</returns>
	private async Task EditAsync(Guid id)
	{
		if (Accept(await Api.GetAsync<RecipeRecordView>($"{Resource}/{id}", PageCancellation)) is { } record)
		{
			await OpenAsync(RecipeForm.From(record));
		}
	}

	/// <summary>
	/// Saves the form and returns to the list.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the outcome shows.</returns>
	private async Task SubmitAsync(RecipeForm form)
	{
		if (await SaveAsync(form.Id, form.ToRequest()))
		{
			Close();
		}
	}

	/// <summary>
	/// Returns to the list without saving.
	/// </summary>
	private void Close()
	{
		Form = null;
		ResetList();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether publishing would change what is offered.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	/// <returns><see langword="true"/> when it is not on offer or has a newer version.</returns>
	private static bool CanPublish(RecipeRecordView recipe) =>
		recipe.Status != CatalogStatus.Published || recipe.Number > recipe.PublishedNumber;

	/// <summary>
	/// Reads what the form shows besides the recipe itself.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the form shows.</returns>
	private async Task OpenAsync(RecipeForm form)
	{
		await directory.SearchAsync(string.Empty, PageCancellation);
		await directory.IncludeAsync(
			form.Lines.SelectMany(line => line.SubstituteIds.Append(line.IngredientId.GetValueOrDefault())).Where(id => id != Guid.Empty),
			PageCancellation);
		Published = null;
		if (form is { Id: { } id, PublishedNumber: > 0 })
		{
			// A withdrawn recipe has no computed values to read; the page then says so.
			Published = (await Api.GetAsync<PublishedRecipeView>($"recipes/{id}", PageCancellation)).Value;
		}

		Form = form;
	}

	/// <summary>
	/// Words the latest and the published content version.
	/// </summary>
	/// <param name="number">The latest version.</param>
	/// <param name="published">The published version, or 0.</param>
	/// <returns>The words.</returns>
	private static string Versions(int number, int published) => published == 0
		? string.Create(CultureInfo.InvariantCulture, $"{number}, not published")
		: string.Create(CultureInfo.InvariantCulture, $"{number}, published {published}");

	/// <summary>
	/// Gives an input its identifier.
	/// </summary>
	/// <param name="id">The HTML id of the field.</param>
	/// <returns>The attributes of the input.</returns>
	private static Dictionary<string, object> Id(string id) => new(StringComparer.Ordinal) { ["id"] = id };
	#endregion
}
