namespace Veyra.ViewModels.Screens;

using System.Text.Json;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Gives the gym screens the workouts that were done, also those that still wait to be sent.
/// </summary>
/// <param name="services">The shared services.</param>
public abstract class WorkoutScreenViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The quarters that hold the current month and the twelve before it.
	/// </summary>
	private const int YearQuarters = 5;

	/// <summary>
	/// The months of a quarter. A quarter has at most 92 days, the longest period the server lists at once.
	/// </summary>
	private const int MonthsPerQuarter = 3;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the workouts that are known.
	/// </summary>
	public WorkoutLog Log { get; private set; } = WorkoutLog.Empty;

	/// <summary>
	/// Gets the current date in the home time zone.
	/// </summary>
	public DateOnly Today { get; private protected set; }

	/// <summary>
	/// Gets a value indicating whether reading <see cref="Log"/> has ended, with or without success.
	/// </summary>
	public bool IsLogRead { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the whole period was read, from the server or from the copy on the phone. Otherwise
	/// workouts can be missing, and nothing may be said about what was not done.
	/// </summary>
	public bool IsLogComplete { get; private set; }
	#endregion

	#region Protected Methods
	/// <summary>
	/// Reads the workouts of the current quarter and the year before it. Whole quarters keep the same address every day, so
	/// the copy on the phone answers later without a connection.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when <see cref="Log"/> is filled.</returns>
	protected async Task ReadLogAsync(CancellationToken cancellationToken)
	{
		Today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		var sessions = new List<SessionView>();
		var quarter = new DateOnly(Today.Year, Today.Month - ((Today.Month - 1) % MonthsPerQuarter), 1);
		var isReachable = !IsStale;
		var isComplete = true;
		for (var count = 0; count < YearQuarters && State != ScreenState.FeatureOff; count++)
		{
			// After a first failure only the copies on the phone are read, so that a gym without a connection does not wait for
			// each quarter in turn.
			var request = Endpoints.Sessions(quarter, quarter.AddMonths(MonthsPerQuarter).AddDays(-1));
			var listed = isReachable
				? await ReadAsync(request, cancellationToken).ConfigureAwait(false)
				: await Services.Cache.ReadAsync<IReadOnlyList<SessionView>>(request.Path, cancellationToken).ConfigureAwait(false);
			isReachable = isReachable && listed is not null && !IsStale;
			isComplete = isComplete && listed is not null;
			sessions.AddRange(listed ?? []);
			quarter = quarter.AddMonths(-MonthsPerQuarter);
		}

		var done = sessions
			.Where(session => session.Kind == ActivityKind.Strength || session.Exercises is { Count: > 0 })
			.Select(session => new WorkoutVisit(session.Date, session.StartedAtUtc, session.Minutes, session.Exercises ?? []));
		Log = new WorkoutLog([.. await ReadWaitingAsync(cancellationToken).ConfigureAwait(false), .. done]);
		IsLogRead = true;
		IsLogComplete = isComplete;
	}

	/// <summary>
	/// Reads the workouts that still wait to be sent.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The workouts, newest first.</returns>
	protected async Task<IReadOnlyList<WorkoutVisit>> ReadWaitingAsync(CancellationToken cancellationToken)
	{
		var zone = await HomeZoneAsync(cancellationToken).ConfigureAwait(false);
		var actions = await PendingAsync(OfflineActionKind.LogSession, cancellationToken).ConfigureAwait(false);
		return
		[
			.. actions
				.Select(action => action.Body.Deserialize<LogSessionRequest>(ApiJson.Options))
				.OfType<LogSessionRequest>()
				.Where(request => request.Kind == ActivityKind.Strength || request.Exercises is { Count: > 0 })
				.OrderByDescending(request => request.StartedAtUtc)
				.Select(request => ToVisit(request, zone)),
		];
	}

	/// <summary>
	/// Describes a workout as it will be stored.
	/// </summary>
	/// <param name="request">The request that saves it.</param>
	/// <param name="zone">The home time zone, which decides the date.</param>
	/// <returns>The visit.</returns>
	protected static WorkoutVisit ToVisit(LogSessionRequest request, TimeZoneInfo zone)
	{
		ArgumentNullException.ThrowIfNull(request);
		var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(request.StartedAtUtc, zone).DateTime);
		return new WorkoutVisit(date, request.StartedAtUtc, request.Minutes, request.Exercises ?? []);
	}
	#endregion
}
