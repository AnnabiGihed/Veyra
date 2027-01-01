namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the supplements screen; doses come from the person or a professional, never from the app.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="synchronizer">Applies changed reminders to the phone.</param>
public sealed class SupplementsViewModel(ScreenServices services, IDeviceSynchronizer synchronizer) : ScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets the supplements and medicines.
	/// </summary>
	public IReadOnlyList<SupplementView> Items { get; private set; } = [];

	/// <summary>
	/// Gets today's doses.
	/// </summary>
	public IReadOnlyList<PlannedDoseView> Doses { get; private set; } = [];

	/// <summary>
	/// Gets or sets the name of a new entry.
	/// </summary>
	public string NewName { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the dose text of a new entry, as the person was told.
	/// </summary>
	public string NewDose { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the daily time of a new entry.
	/// </summary>
	public TimeOnly? NewTime { get; set; }

	/// <summary>
	/// Gets or sets whether a new entry is a supplement or a medicine.
	/// </summary>
	public SupplementKind NewKind { get; set; } = SupplementKind.Supplement;

	/// <summary>
	/// Gets or sets who chose a new entry.
	/// </summary>
	public SupplementOrigin NewOrigin { get; set; } = SupplementOrigin.SelfChosen;
	#endregion

	#region Fields
	/// <summary>
	/// Today in the home time zone, the day whose doses are shown.
	/// </summary>
	private DateOnly today;
	#endregion

	#region Editing
	/// <summary>
	/// Gets the supplement being edited, or <see langword="null"/>.
	/// </summary>
	public SupplementForm? Form { get; private set; }

	/// <summary>
	/// Starts editing a supplement.
	/// </summary>
	/// <param name="item">The supplement.</param>
	public void Edit(SupplementView item)
	{
		Form = SupplementForm.From(item);
		Notify();
	}

	/// <summary>
	/// Leaves the supplement as it is.
	/// </summary>
	public void CancelEdit()
	{
		Form = null;
		Notify();
	}

	/// <summary>
	/// Adds a time of day, up to <see cref="SupplementForm.MaximumTimes"/>.
	/// </summary>
	public void AddTime()
	{
		if (Form is { Times.Count: < SupplementForm.MaximumTimes })
		{
			Form.Times.Add(null);
			Notify();
		}
	}

	/// <summary>
	/// Takes a time of day away.
	/// </summary>
	/// <param name="index">Its position in the list.</param>
	public void RemoveTime(int index)
	{
		Form?.Times.RemoveAt(index);
		Notify();
	}

	/// <summary>
	/// Saves the edited supplement and then updates the reminders on the phone.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the reminders follow the saved schedule.</returns>
	public async Task SaveEditAsync(CancellationToken cancellationToken)
	{
		if (Form is not { } form)
		{
			return;
		}

		if (string.IsNullOrWhiteSpace(form.Name))
		{
			Say("Common.NameMissing", isProblem: true);
			return;
		}

		if (form.Times.Contains(null))
		{
			SayFillIn();
			return;
		}

		var request = Endpoints.UpdateSupplement(form.Id, new UpdateSupplementRequest(form.ToRequest(), form.Version));
		if (await ApplyAsync(request, cancellationToken).ConfigureAwait(false))
		{
			Form = null;
			await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
			Notify();
		}
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Adds a daily entry.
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

		if (NewTime is not { } time)
		{
			SayFillIn();
			return;
		}

		var request = new SupplementRequest(NewName.Trim(), NewKind, NewOrigin, NewDose.Trim(), Enum.GetValues<DayOfWeek>(), [time], true);
		if (await ApplyAsync(Endpoints.CreateSupplement(request), cancellationToken).ConfigureAwait(false))
		{
			NewName = string.Empty;
			NewDose = string.Empty;
			NewTime = null;
			Notify();
		}
	}

	/// <summary>
	/// Removes an entry.
	/// </summary>
	/// <param name="id">The entry.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task RemoveAsync(Guid id, CancellationToken cancellationToken) => ApplyAsync(Endpoints.DeleteSupplement(id), cancellationToken);

	/// <summary>
	/// Records a dose as taken or skipped.
	/// </summary>
	/// <param name="dose">The planned dose.</param>
	/// <param name="status">What happened.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task MarkAsync(PlannedDoseView dose, DoseStatus status, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(dose);
		return ApplyAsync(Endpoints.MarkDose(dose.SupplementId, today, dose.Slot, new MarkDoseRequest(status)), cancellationToken);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Items.Count > 0;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		Items = await ReadAsync(Endpoints.Supplements(), cancellationToken).ConfigureAwait(false) ?? [];
		if (State is not (ScreenState.FeatureOff or ScreenState.Failed))
		{
			Doses = await ReadAsync(Endpoints.Doses(today), cancellationToken).ConfigureAwait(false) ?? [];
		}
	}
	#endregion
}
