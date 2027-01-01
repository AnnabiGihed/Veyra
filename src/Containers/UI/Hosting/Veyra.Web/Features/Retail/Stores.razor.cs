namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff create and change stores.
/// </summary>
public partial class Stores
{
	#region Properties
	/// <summary>
	/// Gets or sets the edited store, or nothing while the list shows.
	/// </summary>
	private StoreForm? Form { get; set; }

	/// <inheritdoc />
	protected override string ListPath => "admin/retail/stores";
	#endregion

	#region Event Handlers
	/// <summary>
	/// Opens an empty form.
	/// </summary>
	private void Create() => Form = new StoreForm();

	/// <summary>
	/// Opens the form of a listed store.
	/// </summary>
	/// <param name="store">The store.</param>
	private void Edit(StoreView store) => Form = StoreForm.From(store);

	/// <summary>
	/// Saves the form and returns to the list.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the outcome shows.</returns>
	private async Task SaveAsync(StoreForm form)
	{
		var request = form.ToRequest();
		var isSaved = await ChangeAsync(
			token => form.Id is { } id
				? Api.PutAsync<StoreView>($"{ListPath}/{id}", request, token)
				: Api.PostAsync<StoreView>(ListPath, request, token),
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
	/// Gives an input its identifier.
	/// </summary>
	/// <param name="id">The HTML id of the field.</param>
	/// <returns>The attributes of the input.</returns>
	private static Dictionary<string, object> Id(string id) => new(StringComparer.Ordinal) { ["id"] = id };
	#endregion
}
