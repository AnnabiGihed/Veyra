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
	/// Gets the current day.
	/// </summary>
	public TodayView? Day { get; private set; }

	/// <summary>
	/// Gets the water recorded on the phone that the server has not counted yet, in millilitres.
	/// </summary>
	public int PendingWaterMl => pendingWater.Sum(action => action.Body.GetProperty("amountMl").GetInt32());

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
		pendingChecks = await PendingAsync(OfflineActionKind.RoutineCheckOff, cancellationToken).ConfigureAwait(false);
		pendingWater = await PendingAsync(OfflineActionKind.AddWater, cancellationToken).ConfigureAwait(false);
		await alarms.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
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
