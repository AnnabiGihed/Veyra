namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff record whether a price source may be used.
/// </summary>
public partial class Sources
{
	#region Properties
	/// <summary>
	/// Gets or sets the edited grant, or nothing while the list shows.
	/// </summary>
	private SourceGrantForm? Form { get; set; }

	/// <inheritdoc />
	protected override string ListPath => "admin/retail/sources";
	#endregion

	#region Event Handlers
	/// <summary>
	/// Opens the grant of a listed source.
	/// </summary>
	/// <param name="source">The source.</param>
	private void Edit(SourceView source) => Form = SourceGrantForm.From(source);

	/// <summary>
	/// Saves the decision and returns to the list.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the outcome shows.</returns>
	private async Task SaveAsync(SourceGrantForm form)
	{
		var request = form.ToRequest();
		if (await ChangeAsync(token => Api.PutAsync<SourceView>($"{ListPath}/{Uri.EscapeDataString(form.Name)}", request, token), "Saved."))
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
