namespace Veyra.Application.Features.Activity.GetGymHistory;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Handles <see cref="GetGymHistoryQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The sessions.</param>
/// <param name="estimator">The visibility of estimates.</param>
/// <param name="calendar">The current date of the person.</param>
public sealed class GetGymHistoryQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	ActivityEstimator estimator,
	AccountCalendar calendar)
	: IQueryHandler<GetGymHistoryQuery, GymHistoryView>
{
	#region Constants
	/// <summary>
	/// How many days back an exercise still counts as known.
	/// </summary>
	private const int HistoryDays = 180;

	/// <summary>
	/// The number of earlier sessions offered to repeat.
	/// </summary>
	private const int ShownSessions = 5;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<GymHistoryView>> Handle(GetGymHistoryQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<GymHistoryView>();
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var stored = await activity.ListSessionsAsync(context.AccountId, today.AddDays(-HistoryDays), today, cancellationToken).ConfigureAwait(false);
		var sessions = stored.Where(session => session.Exercises.Count > 0).OrderByDescending(session => session.StartedAtUtc).ToList();
		var policy = estimator.Visible();
		var lastTimes = sessions
			.SelectMany(session => session.Exercises.Select(exercise => new LastExerciseView(session.Date, exercise, session.StartedAtUtc)))
			.DistinctBy(last => (last.Exercise.Code, last.Exercise.Name?.ToUpperInvariant()));
		return new GymHistoryView(
			[.. lastTimes],
			[.. sessions.Take(ShownSessions).Select(session => SessionView.From(session, policy))]);
	}
	#endregion
}
