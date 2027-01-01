namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists and edits the person's own foods.
/// </summary>
public partial class OwnFoods
{
	#region Parameters
	/// <summary>
	/// Gets or sets a barcode the food log did not know, to start a new food with.
	/// </summary>
	[SupplyParameterFromQuery]
	public string? Barcode { get; set; }
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override async Task OnInitializedAsync()
	{
		await base.OnInitializedAsync();
		if (!string.IsNullOrWhiteSpace(Barcode))
		{
			await Model.StartFromBarcodeAsync(Barcode, Cancel);
		}
	}
	#endregion
}
