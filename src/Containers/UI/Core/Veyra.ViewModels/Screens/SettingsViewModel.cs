namespace Veyra.ViewModels.Screens;

using System.Text.Json;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the settings screen: language, zone, notifications, export, sign-out and account deletion.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="exports">Saves the exported data.</param>
/// <param name="synchronizer">Applies notification changes to the phone.</param>
/// <param name="healthConnect">Reads Health Connect.</param>
/// <param name="drafts">Tells whether something was begun and not finished.</param>
public sealed class SettingsViewModel(
	ScreenServices services,
	IExportSaver exports,
	IDeviceSynchronizer synchronizer,
	IHealthConnectReader healthConnect,
	IDraftStore drafts) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The days of records an import reads, within what Health Connect gives without a history permission.
	/// </summary>
	private const int ImportDays = 30;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the account, or null.
	/// </summary>
	public AccountProfile? Account { get; private set; }

	/// <summary>
	/// Gets the notification settings, or null.
	/// </summary>
	public NotificationSettingsView? Notifications { get; private set; }

	/// <summary>
	/// Gets or sets the language of texts and notifications.
	/// </summary>
	public AppLanguage Language { get; set; }

	/// <summary>
	/// Gets or sets the home time zone.
	/// </summary>
	public string TimeZoneId { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets when quiet hours start.
	/// </summary>
	public TimeOnly? QuietFrom { get; set; }

	/// <summary>
	/// Gets or sets when quiet hours end.
	/// </summary>
	public TimeOnly? QuietTo { get; set; }

	/// <summary>
	/// Gets or sets the reminders allowed per day.
	/// </summary>
	public int DailyBudget { get; set; }

	/// <summary>
	/// Gets a value indicating whether this phone can read Health Connect.
	/// </summary>
	public bool HasHealthConnect { get; private set; }

	/// <summary>
	/// Gets how many records the last import added, or null.
	/// </summary>
	public int? ImportedCount { get; private set; }

	/// <summary>
	/// Gets the number of unsent actions that leaving would discard; above zero the person is asked first.
	/// </summary>
	public int UnsentCount { get; private set; }

	/// <summary>
	/// Gets a value indicating whether leaving would discard a workout or a night that is not finished.
	/// </summary>
	public bool HasDraft { get; private set; }

	/// <summary>
	/// Gets the departure waiting for a confirmation, or null.
	/// </summary>
	public DepartureKind? Confirming { get; private set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Saves language and home zone.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public async Task SavePreferencesAsync(CancellationToken cancellationToken)
	{
		var request = new ChangePreferencesRequest(Language, TimeZoneId.Trim());
		var result = await ChangeAsync(Endpoints.ChangePreferences(request), cancellationToken).ConfigureAwait(false);
		if (result.Value is null)
		{
			return;
		}

		// Kept before the words change: what redraws on that change, as the phone's widget does, takes the language from the
		// copy on the phone and would otherwise bring the old one back.
		if (!IsDemo)
		{
			await Services.Cache.WriteAsync(Endpoints.Account().Path, result.Value, cancellationToken).ConfigureAwait(false);
		}

		Localizer.Use(result.Value.Language);
		await LoadAsync(cancellationToken).ConfigureAwait(false);
		await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Saves quiet hours and the daily budget.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task SaveNotificationsAsync(CancellationToken cancellationToken) =>
		SaveNotificationsAsync(Notifications?.ToChoices() ?? [], cancellationToken);

	/// <summary>
	/// Switches a reminder category on or off.
	/// </summary>
	/// <param name="category">The kind of reminder.</param>
	/// <param name="isEnabled">The wanted state.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task SetCategoryAsync(ReminderCategory category, bool isEnabled, CancellationToken cancellationToken) =>
		SaveNotificationsAsync(Notifications?.ToChoicesWith(category, isEnabled) ?? [], cancellationToken);

	/// <summary>
	/// Saves a copy of the account data where the person chooses.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task ExportAsync(CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(Endpoints.Export(), cancellationToken).ConfigureAwait(false);
		if (result.Value is null)
		{
			return;
		}

		var content = JsonSerializer.SerializeToUtf8Bytes(result.Value, ApiJson.Options);
		if (await exports.SaveAsync("veyra-export.json", content, cancellationToken).ConfigureAwait(false))
		{
			Say("Settings.Exported", isProblem: false);
		}
	}

	/// <summary>
	/// Reads the last thirty days from Health Connect after the person allows it, and sends them.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task ImportHealthAsync(CancellationToken cancellationToken)
	{
		if (!await healthConnect.RequestAccessAsync(cancellationToken).ConfigureAwait(false))
		{
			Say("Settings.HealthDenied", isProblem: true);
			return;
		}

		var now = Services.Clock.GetUtcNow();
		HealthBatch batch;
		try
		{
			batch = await healthConnect.ReadAsync(now.AddDays(-ImportDays), now, cancellationToken).ConfigureAwait(false);
		}
		catch (HealthReadException)
		{
			ImportedCount = null;
			Say("Settings.HealthUnreadable", isProblem: true);
			return;
		}

		var result = await ChangeAsync(Endpoints.ImportHealth(batch), cancellationToken).ConfigureAwait(false);
		if (result.Value is { } tally)
		{
			Say("Settings.HealthImported", isProblem: false);
			ImportedCount = tally.Imported;
			Notify();
		}
	}

	/// <summary>
	/// Asks for confirmation before signing out or deleting the account.
	/// </summary>
	/// <param name="departure">What the person wants.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the question is shown.</returns>
	public async Task RequestAsync(DepartureKind departure, CancellationToken cancellationToken)
	{
		UnsentCount = (await Services.Outbox.ReadAsync(cancellationToken).ConfigureAwait(false)).UnsentCount;
		HasDraft = await drafts.ReadAsync(cancellationToken).ConfigureAwait(false) is not { Workout: null, Night: null };
		Confirming = departure;
		Notify();
	}

	/// <summary>
	/// Drops the question.
	/// </summary>
	public void Cancel()
	{
		Confirming = null;
		Notify();
	}

	/// <summary>
	/// Signs out or deletes the account after the confirmation.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether the person left.</returns>
	public async Task<bool> ConfirmAsync(CancellationToken cancellationToken)
	{
		var departure = Confirming;
		Confirming = null;
		if (departure == DepartureKind.SignOut)
		{
			await Services.Sessions.SignOutAsync(cancellationToken).ConfigureAwait(false);
			return true;
		}

		if (departure != DepartureKind.DeleteAccount)
		{
			return false;
		}

		var error = await Services.Sessions.DeleteAccountAsync(cancellationToken).ConfigureAwait(false);
		if (error is null)
		{
			return true;
		}

		Say("Settings.DeleteFailed", isProblem: true);
		return false;
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		HasHealthConnect = !IsDemo
			&& await healthConnect.GetAvailabilityAsync(cancellationToken).ConfigureAwait(false) != HealthConnectAvailability.NotAvailable;
		Account = await ReadAsync(Endpoints.Account(), cancellationToken).ConfigureAwait(false);
		Language = Account?.Language ?? Localizer.Language;
		TimeZoneId = Account?.TimeZoneId ?? Services.Zone.TimeZoneId;
		Notifications = await ReadAsync(Endpoints.NotificationSettings(), cancellationToken).ConfigureAwait(false);
		QuietFrom = Notifications?.QuietFrom;
		QuietTo = Notifications?.QuietTo;
		DailyBudget = Notifications?.DailyBudget ?? 0;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Saves which reminders are sent and applies them to the phone.
	/// </summary>
	/// <param name="categories">The choices of every category; one that is left out goes back to its default.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the categories are saved and the reminders follow them.</returns>
	private async Task SaveNotificationsAsync(IReadOnlyList<CategoryChoiceRequest> categories, CancellationToken cancellationToken)
	{
		var request = new SaveNotificationSettingsRequest(Notifications?.Version, QuietFrom, QuietTo, DailyBudget, categories);
		if (await ApplyAsync(Endpoints.SaveNotificationSettings(request), cancellationToken).ConfigureAwait(false))
		{
			await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
		}
	}
	#endregion
}
