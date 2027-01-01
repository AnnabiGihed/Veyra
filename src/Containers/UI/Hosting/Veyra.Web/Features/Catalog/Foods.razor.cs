namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff create, change, publish and withdraw foods.
/// </summary>
public partial class Foods
{
	#region Fields
	/// <summary>
	/// The ingredients the form can choose from.
	/// </summary>
	private IngredientDirectory directory = default!; // Set in OnInitialized, before the first render.
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the edited food, or nothing while the list shows.
	/// </summary>
	private FoodForm? Form { get; set; }

	/// <inheritdoc />
	protected override string Resource => "admin/catalog/foods";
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
	private Task CreateAsync() => OpenAsync(new FoodForm());

	/// <summary>
	/// Opens the form of a stored food, with its current version.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <returns>A task that completes when the form shows.</returns>
	private async Task EditAsync(Guid id)
	{
		if (Accept(await Api.GetAsync<FoodRecordView>($"{Resource}/{id}", PageCancellation)) is { } record)
		{
			await OpenAsync(FoodForm.From(record));
		}
	}

	/// <summary>
	/// Saves the form and returns to the list.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the outcome shows.</returns>
	private async Task SubmitAsync(FoodForm form)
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
	/// Gives an input its identifier.
	/// </summary>
	/// <param name="id">The HTML id of the field.</param>
	/// <returns>The attributes of the input.</returns>
	private static Dictionary<string, object> Id(string id) => new(StringComparer.Ordinal) { ["id"] = id };

	/// <summary>
	/// Reads the ingredients of the choice and shows the form.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the form shows.</returns>
	private async Task OpenAsync(FoodForm form)
	{
		await directory.SearchAsync(string.Empty, PageCancellation);
		await directory.IncludeAsync(form.IngredientId is { } id ? [id] : [], PageCancellation);
		Form = form;
	}
	#endregion
}
