namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the pantry screen.
/// </summary>
/// <param name="services">The shared services.</param>
public sealed class PantryViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The days before expiry from which an item is warned about.
	/// </summary>
	private const int ExpiryWarningDays = 3;
	#endregion

	#region Fields
	/// <summary>
	/// The number of pages shown.
	/// </summary>
	private int pages = 1;

	/// <summary>
	/// The date of today.
	/// </summary>
	private DateOnly today;
	#endregion

	#region Properties
	/// <summary>
	/// Gets what is at home.
	/// </summary>
	public IReadOnlyList<PantryItemView> Items { get; private set; } = [];

	/// <summary>
	/// Gets how many items the pantry holds.
	/// </summary>
	public int Total { get; private set; }

	/// <summary>
	/// Gets the item being corrected, or null when adding one.
	/// </summary>
	public PantryItemView? Editing { get; private set; }

	/// <summary>
	/// Gets or sets why a quantity changes.
	/// </summary>
	public AdjustmentReason Reason { get; set; } = AdjustmentReason.Corrected;

	/// <summary>
	/// Gets or sets the name of a new item.
	/// </summary>
	public string NewName { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the quantity of a new item.
	/// </summary>
	public decimal? NewQuantity { get; set; } = 1;

	/// <summary>
	/// Gets or sets the unit of a new item.
	/// </summary>
	public QuantityUnit NewUnit { get; set; } = QuantityUnit.Piece;

	/// <summary>
	/// Gets or sets where a new item is kept.
	/// </summary>
	public StorageKind NewStorage { get; set; } = StorageKind.Ambient;

	/// <summary>
	/// Gets or sets when a new item expires.
	/// </summary>
	public DateOnly? NewExpiry { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Fills in a common product. The person can change every value before adding it.
	/// </summary>
	/// <param name="grocery">The product.</param>
	public void Fill(CommonGrocery grocery)
	{
		var preset = GroceryPreset.Of(grocery);
		NewName = Localizer.Name(grocery);
		NewQuantity = preset.Quantity;
		NewUnit = preset.Unit;
		NewStorage = preset.Storage;
		Notify();
	}

	/// <summary>
	/// Adds an item.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public async Task AddAsync(CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(NewName))
		{
			Say("Common.NameMissing", isProblem: true);
			return;
		}

		if (NewQuantity is not { } quantity)
		{
			SayFillIn();
			return;
		}

		var request = new SavePantryItemRequest(
			Editing?.IngredientId, NewName.Trim(), quantity, NewUnit, NewExpiry, NewStorage, Editing?.Version);
		var call = Editing is { } item ? Endpoints.UpdatePantryItem(item.Id, request) : Endpoints.AddPantryItem(request);
		if (await ApplyAsync(call, cancellationToken).ConfigureAwait(false))
		{
			StartNew();
		}
	}

	/// <summary>
	/// Changes the quantity of an item and says why.
	/// </summary>
	/// <param name="id">The item.</param>
	/// <param name="delta">The change.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public Task AdjustAsync(Guid id, decimal delta, CancellationToken cancellationToken) =>
		ApplyAsync(Endpoints.AdjustPantryItem(id, new AdjustPantryItemRequest(delta, Reason)), cancellationToken);

	/// <summary>
	/// Puts an item in the form to correct it.
	/// </summary>
	/// <param name="item">The stored item to change.</param>
	public void Edit(PantryItemView item)
	{
		ArgumentNullException.ThrowIfNull(item);
		Editing = item;
		NewName = item.Name;
		NewQuantity = item.Quantity;
		NewUnit = item.Unit;
		NewStorage = item.Storage;
		NewExpiry = item.ExpiresOn;
		Notify();
	}

	/// <summary>
	/// Empties the form.
	/// </summary>
	public void StartNew()
	{
		Editing = null;
		NewName = string.Empty;
		NewQuantity = 1;
		NewExpiry = null;
		Notify();
	}

	/// <summary>
	/// Reads the next page of the pantry.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the items are shown.</returns>
	public async Task LoadMoreAsync(CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(Endpoints.PantryPage(pages + 1), cancellationToken).ConfigureAwait(false);
		if (result.Value is { } next)
		{
			pages++;
			Items = Items.Concat(next.Items).DistinctBy(item => item.Id).ToList();
			Total = next.Total;
			Notify();
		}
	}

	/// <summary>
	/// Tells how close an item is to its expiry date.
	/// </summary>
	/// <param name="item">The stored item.</param>
	/// <returns>The text key of the warning, or null.</returns>
	public string? ExpiryWarning(PantryItemView item)
	{
		ArgumentNullException.ThrowIfNull(item);
		if (item.ExpiresOn is not { } expiry || expiry > today.AddDays(ExpiryWarningDays))
		{
			return null;
		}

		return expiry < today ? "Pantry.Expired" : "Pantry.ExpiresSoon";
	}

	/// <summary>
	/// Removes an item.
	/// </summary>
	/// <param name="id">The item.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task RemoveAsync(Guid id, CancellationToken cancellationToken) => ApplyAsync(Endpoints.DeletePantryItem(id), cancellationToken);
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Items.Count > 0;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		var page = await ReadAsync(Endpoints.PantryPage(1), cancellationToken).ConfigureAwait(false);
		pages = 1;
		Items = page?.Items ?? [];
		Total = page?.Total ?? 0;
	}
	#endregion
}
