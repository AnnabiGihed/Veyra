namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the Today screen.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="alarms">Keeps the phone's alarms in line and reports problems with them.</param>
public sealed class TodayViewModel(ScreenServices services, IAlarmCoordinator alarms) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// How long the setup card stays away after "later".
	/// </summary>
	private const int SnoozeDays = 7;
	#endregion

	#region Fields
	/// <summary>
	/// The routine ticks waiting to be sent, which already show as done.
	/// </summary>
	private IReadOnlyList<OfflineAction> pendingChecks = [];

	/// <summary>
	/// The drinks waiting to be sent, which already count.
	/// </summary>
	private IReadOnlyList<OfflineAction> pendingWater = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets what the last synchronization found about the alarms, or null without a session.
	/// </summary>
	public AlarmReport? Alarms => alarms.Latest;

	/// <summary>
	/// Gets the name to greet the person by, or null when none was given.
	/// </summary>
	public string? PersonName { get; private set; }

	/// <summary>
	/// Gets the current day.
	/// </summary>
	public TodayView? Day { get; private set; }

	/// <summary>
	/// Gets the water recorded on the phone that the server has not counted yet, in millilitres.
	/// </summary>
	public int PendingWaterMl => pendingWater.Sum(action => action.Body.GetProperty("amountMl").GetInt32());

	/// <summary>
	/// Gets the setup steps to remind of; empty when nothing is missing or the person asked to be left alone for now.
	/// </summary>
	public IReadOnlyList<SetupStep> OpenSteps { get; private set; } = [];

	/// <summary>
	/// Gets a value indicating whether no feature is on yet, so the setup starts with choosing some.
	/// </summary>
	public bool HasNoFeatures { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the person agreed to an earlier consent text and can read the current one in this app.
	/// </summary>
	public bool HasNewConsentText { get; private set; }

	/// <summary>
	/// Gets the home zone that times are shown in.
	/// </summary>
	public TimeZoneInfo Zone { get; private set; } = TimeZoneInfo.Utc;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public override void Follow() => alarms.LatestChanged += OnLatestChanged;

	/// <inheritdoc />
	public override void Unfollow() => alarms.LatestChanged -= OnLatestChanged;

	/// <summary>
	/// Hides the setup card for a week.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the choice is kept.</returns>
	public async Task SnoozeSetupAsync(CancellationToken cancellationToken)
	{
		OpenSteps = [];
		Notify();
		await Services.Cache.WriteAsync(Endpoints.SetupSnoozeKey, new SetupSnooze(Services.Clock.GetUtcNow().AddDays(SnoozeDays)), cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Tells whether a task's check-off still waits for the server.
	/// </summary>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>The waiting value, or null.</returns>
	public bool? PendingCompletion(Guid stableId)
	{
		var path = Endpoints.CompleteOccurrence(stableId, new CompletionRequest(Guid.Empty, default, false)).Path;
		var action = pendingChecks.LastOrDefault(item => string.Equals(item.Path, path, StringComparison.Ordinal));
		return action?.Body.GetProperty("isCompleted").GetBoolean();
	}

	/// <summary>
	/// Checks a routine task off or on, online or not.
	/// </summary>
	/// <param name="task">The planned routine.</param>
	/// <param name="isCompleted">The wanted state.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	public Task<bool> CompleteTaskAsync(OccurrenceView task, bool isCompleted, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(task);
		return RecordAsync(
			OfflineActionKind.RoutineCheckOff,
			task.Name,
			(id, at) => Endpoints.CompleteOccurrence(task.StableId, new CompletionRequest(id, at, isCompleted)),
			cancellationToken);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Day is not null && HasSection(Day);

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		Zone = await HomeZoneAsync(cancellationToken).ConfigureAwait(false);
		Day = await ReadAsync(Endpoints.Today(), cancellationToken).ConfigureAwait(false);
		PersonName = (await ReadAsync(Endpoints.Account(), cancellationToken).ConfigureAwait(false))?.Name;
		pendingChecks = await PendingAsync(OfflineActionKind.RoutineCheckOff, cancellationToken).ConfigureAwait(false);
		pendingWater = await PendingAsync(OfflineActionKind.AddWater, cancellationToken).ConfigureAwait(false);
		await LoadSetupAsync(cancellationToken).ConfigureAwait(false);
		await alarms.SynchronizeAsync(cancellationToken).ConfigureAwait(false);

		// Sent without the fallback and messages of ReadAsync: agreeing needs a connection, and a failure here must not disturb the day.
		var privacy = await Services.Api.SendAsync(Endpoints.Privacy(), cancellationToken).ConfigureAwait(false);
		HasNewConsentText = privacy.Value?.Consents.Any(consent => consent.IsForEarlierText && PrivacyViewModel.CanAccept(consent)) ?? false;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads which setup steps to remind of.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the steps are known.</returns>
	private async Task LoadSetupAsync(CancellationToken cancellationToken)
	{
		var missing = (await ReadAsync(Endpoints.Setup(), cancellationToken).ConfigureAwait(false))?.Missing ?? [];
		HasNoFeatures = missing.Contains(SetupStep.Features);
		var snooze = await Services.Cache.ReadAsync<SetupSnooze>(Endpoints.SetupSnoozeKey, cancellationToken).ConfigureAwait(false);
		var isSnoozed = snooze is not null && Services.Clock.GetUtcNow() < snooze.UntilUtc;
		OpenSteps = isSnoozed ? [] : [.. missing.Where(step => Enum.IsDefined(step) && step != SetupStep.Features)];
	}

	/// <summary>
	/// Redraws the warnings after a permission or the schedule changed.
	/// </summary>
	/// <param name="sender">The coordinator.</param>
	/// <param name="arguments">Nothing.</param>
	private void OnLatestChanged(object? sender, EventArgs arguments) => Notify();

	/// <summary>
	/// Tells whether it has section.
	/// </summary>
	/// <param name="day">The overview of today.</param>
	/// <returns>Whether at least one part of the day has something to show.</returns>
	private static bool HasSection(TodayView day) =>
		new object?[] { day.Sleep, day.Routines, day.Meals, day.Hydration, day.Food, day.Activity, day.Supplements, day.Shopping }
			.Any(section => section is not null);
	#endregion
}
