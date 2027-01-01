namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff create, change, publish and withdraw ingredients.
/// </summary>
public partial class Ingredients
{
	#region Properties
	/// <summary>
	/// Gets or sets the edited ingredient, or nothing while the list shows.
	/// </summary>
	private IngredientForm? Form { get; set; }

	/// <inheritdoc />
	protected override string Resource => "admin/catalog/ingredients";
	#endregion

	#region Event Handlers
	/// <summary>
	/// Opens an empty form.
	/// </summary>
	private void Create() => Form = new IngredientForm();

	/// <summary>
	/// Opens the form of a stored ingredient, with its current version.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <returns>A task that completes when the form shows.</returns>
	private async Task EditAsync(Guid id)
	{
		if (Accept(await Api.GetAsync<IngredientRecordView>($"{Resource}/{id}", PageCancellation)) is { } record)
		{
			Form = IngredientForm.From(record);
		}
	}

	/// <summary>
	/// Saves the form and returns to the list.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the outcome shows.</returns>
	private async Task SubmitAsync(IngredientForm form)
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
	#endregion
}
