namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists, adds, changes and removes the person's own foods.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class OwnFoodsViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets the own foods.
	/// </summary>
	public IReadOnlyList<FoodRecordView> Foods { get; private set; } = [];

	/// <summary>
	/// Gets the food being added or changed.
	/// </summary>
	public OwnFoodForm Form { get; private set; } = new();
	#endregion

	#region Public Methods
	/// <summary>
	/// Puts a saved food in the form.
	/// </summary>
	/// <param name="record">The food.</param>
	public void Edit(FoodRecordView record)
	{
		Form = OwnFoodForm.From(record, Localizer.Language);
		Notify();
	}

	/// <summary>
	/// Empties the form for a new food.
	/// </summary>
	public void StartNew()
	{
		Form = new OwnFoodForm();
		Notify();
	}

	/// <summary>
	/// Starts a new food from a barcode that was looked up elsewhere, and fills in what is known about it.
	/// </summary>
	/// <param name="barcode">The digits under the code.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public Task StartFromBarcodeAsync(string barcode, CancellationToken cancellationToken)
	{
		Form = new OwnFoodForm { Barcode = barcode };
		return PrefillAsync(cancellationToken);
	}

	/// <summary>
	/// Fills the form with what is known about its barcode.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task PrefillAsync(CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(Form.Barcode))
		{
			return;
		}

		var result = await ChangeAsync(Endpoints.PrefillOwnFood(Form.Barcode.Trim()), cancellationToken).ConfigureAwait(false);
		if (result.Value is { } details)
		{
			Form.Fill(details, Localizer.Language);
			Notify();
		}
	}

	/// <summary>
	/// Saves the food in the form.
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

		if (!Form.IsComplete())
		{
			SayFillIn();
			return;
		}

		if (await ApplyAsync(Endpoints.SaveOwnFood(Form.Id, Form.ToRequest(Localizer.Language)), cancellationToken).ConfigureAwait(false))
		{
			StartNew();
		}
	}

	/// <summary>
	/// Removes an own food.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public Task RemoveAsync(Guid id, CancellationToken cancellationToken) => ApplyAsync(Endpoints.DeleteOwnFood(id), cancellationToken);
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Foods.Count > 0;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken) =>
		Foods = (await ReadAsync(Endpoints.OwnFoods(), cancellationToken).ConfigureAwait(false))?.Items ?? [];
	#endregion
}
