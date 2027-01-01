namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows today's routine checklist and answers running late and a late night.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class ChecklistViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Fields
	/// <summary>
	/// The check-offs that were not sent yet.
	/// </summary>
	private IReadOnlyList<OfflineAction> pending = [];

	/// <summary>
	/// The date shown.
	/// </summary>
	private DateOnly today;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the plan of today.
	/// </summary>
	public PlanDayView? Day { get; private set; }

	/// <summary>
	/// Gets the zone the times are shown in.
	/// </summary>
	public TimeZoneInfo Zone { get; private set; } = TimeZoneInfo.Utc;

	/// <summary>
	/// Gets or sets how late the morning runs.
	/// </summary>
	public int? MinutesLate { get; set; }

	/// <summary>
	/// Gets what a late morning still allows.
	/// </summary>
	public LateMorning? Late { get; private set; }

	/// <summary>
	/// Gets what going to bed now costs.
	/// </summary>
	public LateNight? Night { get; private set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether a task counts as done, including a check-off that was not sent yet.
	/// </summary>
	/// <param name="task">The planned routine.</param>
	/// <returns>Whether it is ticked, on the server or in a change waiting to be sent.</returns>
	public bool IsDone(OccurrenceView task)
	{
		ArgumentNullException.ThrowIfNull(task);
		return PendingFor(task)?.Body.GetProperty("isCompleted").GetBoolean() ?? task.CompletedAtUtc is not null;
	}

	/// <summary>
	/// Tells whether a check-off of a task waits to be sent.
	/// </summary>
	/// <param name="task">The planned routine.</param>
	/// <returns>Whether it waits.</returns>
	public bool IsPending(OccurrenceView task) => PendingFor(task) is not null;

	/// <summary>
	/// Checks a task off or on again, also without a connection.
	/// </summary>
	/// <param name="task">The planned routine.</param>
	/// <param name="isDone">Whether the box is now ticked.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	public Task<bool> CheckAsync(OccurrenceView task, bool isDone, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(task);
		return RecordAsync(
			OfflineActionKind.RoutineCheckOff,
			task.Name,
			(id, at) => Endpoints.CompleteOccurrence(task.StableId, new CompletionRequest(id, at, isDone)),
			cancellationToken);
	}

	/// <summary>
	/// Asks what a late morning still allows.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the answer is shown.</returns>
	public async Task RunningLateAsync(CancellationToken cancellationToken)
	{
		if (MinutesLate is not { } minutesLate)
		{
			SayFillIn();
			return;
		}

		var request = Endpoints.RunningLate(new RunningLateRequest(today, minutesLate));
		Late = (await ChangeAsync(request, cancellationToken).ConfigureAwait(false)).Value;
		Notify();
	}

	/// <summary>
	/// Asks what going to bed now costs.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the answer is shown.</returns>
	public async Task LateNightAsync(CancellationToken cancellationToken)
	{
		var request = Endpoints.LateNight(Services.Clock.GetUtcNow());
		Night = (await ChangeAsync(request, cancellationToken).ConfigureAwait(false)).Value;
		Notify();
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Day is { Tasks.Count: > 0 };

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		Zone = await HomeZoneAsync(cancellationToken).ConfigureAwait(false);
		today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		Day = await ReadAsync(Endpoints.PlanDay(today), cancellationToken).ConfigureAwait(false);
		pending = await PendingAsync(OfflineActionKind.RoutineCheckOff, cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the waiting check-off of a task.
	/// </summary>
	/// <param name="task">The planned routine.</param>
	/// <returns>The action, or null.</returns>
	private OfflineAction? PendingFor(OccurrenceView task) =>
		pending.LastOrDefault(action => action.Path.Contains($"/occurrences/{task.StableId}/", StringComparison.Ordinal));
	#endregion
}
