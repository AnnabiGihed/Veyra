namespace Veyra.Web.Features.Retail;

using Microsoft.AspNetCore.Components;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets staff look at price observations, record a price they checked and replace a wrong one by a traceable
///               correction.
/// </summary>
public partial class Observations
{
	#region Fields
	/// <summary>
	/// The stores a price can be recorded for.
	/// </summary>
	private StoreDirectory directory = default!; // Set in OnInitialized, before the first render.
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the edited price, or nothing while the list shows.
	/// </summary>
	private PriceForm? Form { get; set; }

	/// <summary>
	/// Gets or sets the state the list shows, or nothing for all.
	/// </summary>
	private ObservationStatus? Status { get; set; }

	/// <inheritdoc />
	protected override string ListPath => Status is { } status ? $"admin/retail/observations?status={status}" : "admin/retail/observations";
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnInitialized() => directory = new StoreDirectory(Api);
	#endregion

	#region Event Handlers
	/// <summary>
	/// Filters on the chosen state.
	/// </summary>
	/// <param name="args">The chosen entry.</param>
	private void SelectStatus(ChangeEventArgs args)
	{
		Status = Enum.TryParse<ObservationStatus>(args.Value as string, out var value) ? value : null;
		ResetList();
	}

	/// <summary>
	/// Opens an empty form.
	/// </summary>
	/// <returns>A task that completes when the form shows.</returns>
	private Task CreateAsync() => OpenAsync(new PriceForm());

	/// <summary>
	/// Opens the replacement of a listed observation.
	/// </summary>
	/// <param name="observation">The observation.</param>
	/// <returns>A task that completes when the form shows.</returns>
	private Task ReplaceAsync(ObservationView observation) => OpenAsync(PriceForm.Replacing(observation));

	/// <summary>
	/// Records the price and returns to the list.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the outcome shows.</returns>
	private async Task SaveAsync(PriceForm form)
	{
		var request = form.ToRequest();
		var path = form.ReplacesId is { } id ? $"admin/retail/observations/{id}/replacement" : "admin/retail/observations";
		if (await ChangeAsync(token => Api.PostAsync<ObservationView>(path, request, token), "Price recorded."))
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
	/// Reads the stores of the choice and shows the form.
	/// </summary>
	/// <param name="form">The form.</param>
	/// <returns>A task that completes when the form shows.</returns>
	private async Task OpenAsync(PriceForm form)
	{
		Accept(await directory.LoadAsync(form.StoreId, PageCancellation));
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
