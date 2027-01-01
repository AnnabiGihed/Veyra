namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the water screen.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="synchronizer">Applies reminder changes to the phone.</param>
public sealed class WaterViewModel(ScreenServices services, IDeviceSynchronizer synchronizer) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The one-tap amount offered while the person saved none, in millilitres; its button names the amount.
	/// </summary>
	private const int DefaultAmountMl = 250;
	#endregion

	#region Fields
	/// <summary>
	/// The settings that were read.
	/// </summary>
	private HydrationSettingsView? saved;
	#endregion

	#region Properties
	/// <summary>
	/// Gets how many weeks before this one the history shows.
	/// </summary>
	public int WeeksBack { get; private set; }

	/// <summary>
	/// Gets or sets a value indicating whether today counts as a hot day.
	/// </summary>
	public bool IsHotDay { get; set; }

	/// <summary>
	/// Gets or sets the person's own daily target, or null for the calculated one.
	/// </summary>
	public int? OverrideTargetMl { get; set; }

	/// <summary>
	/// Gets or sets the one-tap amounts, separated by spaces or commas.
	/// </summary>
	public string Amounts { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets when the person gets up, for reminders.
	/// </summary>
	public TimeOnly? WakingFrom { get; set; }

	/// <summary>
	/// Gets or sets when the person goes to bed, for reminders.
	/// </summary>
	public TimeOnly? WakingTo { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether water reminders are on.
	/// </summary>
	public bool RemindersEnabled { get; set; }

	/// <summary>
	/// Gets or sets the most reminders a day.
	/// </summary>
	public int? MaxReminders { get; set; }

	/// <summary>
	/// Gets today's water.
	/// </summary>
	public HydrationDayView? Day { get; private set; }

	/// <summary>
	/// Gets this week's totals.
	/// </summary>
	public IReadOnlyList<WaterDayTotal> Week { get; private set; } = [];

	/// <summary>
	/// Gets the one-tap amounts.
	/// </summary>
	public IReadOnlyList<int> QuickAmounts { get; private set; } = [DefaultAmountMl];

	/// <summary>
	/// Gets the drinks that wait for the server.
	/// </summary>
	public IReadOnlyList<OfflineAction> Pending { get; private set; } = [];

	/// <summary>
	/// Gets the total including waiting drinks, in millilitres.
	/// </summary>
	public int TotalMl => (Day?.TotalMl ?? 0) + Pending.Sum(action => action.Body.GetProperty("amountMl").GetInt32());

	/// <summary>
	/// Gets or sets the custom amount in millilitres.
	/// </summary>
	public int? CustomMl { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Records a drink, online or not.
	/// </summary>
	/// <param name="amountMl">The water drunk, in millilitres.</param>
	/// <param name="source">Where it was chosen.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	public Task<bool> AddAsync(int amountMl, WaterSource source, CancellationToken cancellationToken) =>
		RecordAsync(
			OfflineActionKind.AddWater,
			Localizer.Format("Water.Amount", amountMl),
			(id, at) => Endpoints.AddWater(new AddWaterRequest(id, at, at, amountMl, source)),
			cancellationToken);

	/// <summary>
	/// Records the amount typed into the custom field, or says that it is empty.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	public Task<bool> AddCustomAsync(CancellationToken cancellationToken)
	{
		if (CustomMl is { } amountMl)
		{
			return AddAsync(amountMl, WaterSource.Custom, cancellationToken);
		}

		SayFillIn();
		return Task.FromResult(false);
	}

	/// <summary>
	/// Saves the own target, the one-tap amounts and the reminders.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the phone follows the change.</returns>
	public async Task SaveSettingsAsync(CancellationToken cancellationToken)
	{
		var amounts = Amounts
			.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries)
			.Select(text => int.TryParse(text, System.Globalization.CultureInfo.InvariantCulture, out var value) ? value : 0)
			.ToList();
		if (amounts.Count == 0 || amounts.Contains(0))
		{
			Say("Water.AmountsInvalid", isProblem: true);
			return;
		}

		if (WakingFrom is not { } wakingFrom || WakingTo is not { } wakingTo || MaxReminders is not { } maxReminders)
		{
			SayFillIn();
			return;
		}

		var body = new SaveHydrationSettingsRequest(
			OverrideTargetMl,
			amounts,
			wakingFrom,
			wakingTo,
			RemindersEnabled,
			maxReminders,
			saved?.Settings.QuietFrom,
			saved?.Settings.QuietTo,
			saved?.Version ?? 0);
		var request = Endpoints.SaveHydrationSettings(body);
		if (await ApplyAsync(request, cancellationToken).ConfigureAwait(false))
		{
			await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Moves the history by whole weeks, never past this week.
	/// </summary>
	/// <param name="offset">Positive for earlier weeks.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the week is shown.</returns>
	public Task MoveWeekAsync(int offset, CancellationToken cancellationToken)
	{
		WeeksBack = Math.Max(0, WeeksBack + offset);
		return LoadAsync(cancellationToken);
	}

	/// <summary>
	/// Removes a drink the server has.
	/// </summary>
	/// <param name="id">The entry.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task UndoAsync(Guid id, CancellationToken cancellationToken) => ApplyAsync(Endpoints.DeleteWater(id), cancellationToken);
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Day is not null;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		var request = IsHotDay ? Endpoints.HotHydrationDay(today) : Endpoints.HydrationDay(today);
		Day = await ReadAsync(request, cancellationToken).ConfigureAwait(false);
		Pending = await PendingAsync(OfflineActionKind.AddWater, cancellationToken).ConfigureAwait(false);
		if (State is ScreenState.FeatureOff or ScreenState.Failed)
		{
			return;
		}

		var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7) - (7 * WeeksBack));
		Week = await ReadAsync(Endpoints.HydrationWeek(monday), cancellationToken).ConfigureAwait(false) ?? [];
		var settings = await ReadAsync(Endpoints.HydrationSettings(), cancellationToken).ConfigureAwait(false);
		QuickAmounts = settings?.Settings.QuickAmountsMl is { Count: > 0 } amounts ? amounts : [DefaultAmountMl];

		// A reload after a drink must not discard what is being typed into the settings.
		if (settings is not null && settings.Version != saved?.Version)
		{
			var details = settings.Settings;
			OverrideTargetMl = details.OverrideTargetMl;
			Amounts = string.Join(", ", details.QuickAmountsMl);
			WakingFrom = details.WakingFrom;
			WakingTo = details.WakingTo;
			RemindersEnabled = details.RemindersEnabled;
			MaxReminders = details.MaxRemindersPerDay;
		}

		saved = settings;
	}
	#endregion
}
