namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff create and change products and map each to the ingredient it is bought as.
/// </summary>
public partial class Products
{
	#region Fields
	/// <summary>
	/// The ingredients the mapping can choose from.
	/// </summary>
	private IngredientDirectory directory = default!; // Set in OnInitialized, before the first render.
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the edited product, or nothing while the list shows.
	/// </summary>
	private ProductForm? Form { get; set; }

	/// <inheritdoc />
	protected override string ListPath => "admin/retail/products";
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
	private Task CreateAsync() => OpenAsync(new ProductForm());

	/// <summary>
	/// Opens the form of a listed product.
	/// </summary>
	/// <param name="product">The product.</param>
	/// <returns>A task that completes when the form shows.</returns>
	private Task EditAsync(ProductView product) => OpenAsync(ProductForm.From(product));

	/// <summary>
	/// Saves the form and returns to the list.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the outcome shows.</returns>
	private async Task SaveAsync(ProductForm form)
	{
		var request = form.ToRequest();
		var isSaved = await ChangeAsync(
			token => form.Id is { } id
				? Api.PutAsync<ProductView>($"{ListPath}/{id}", request, token)
				: Api.PostAsync<ProductView>(ListPath, request, token),
			"Saved.");
		if (isSaved)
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
	/// Reads the ingredients of the choice and shows the form.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the form shows.</returns>
	private async Task OpenAsync(ProductForm form)
	{
		await directory.SearchAsync(string.Empty, PageCancellation);
		await directory.IncludeAsync(form.IngredientId is { } id ? [id] : [], PageCancellation);
		Form = form;
	}

	/// <summary>
	/// Gives an input its identifier.
	/// </summary>
	/// <param name="id">The HTML id of the field.</param>
	/// <returns>The attributes of the input.</returns>
	private static Dictionary<string, object> Id(string id) => new(StringComparer.Ordinal) { ["id"] = id };
	#endregion
}
