namespace Veyra.Application.Features.Activity.GetActivityDay;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetActivityDayQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The activity.</param>
/// <param name="estimator">The visibility of estimates.</param>
/// <param name="forecast">The weather.</param>
/// <param name="calendar">Tells the local date of the account; only today proposes a new day for a missed activity.</param>
public sealed class GetActivityDayQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	ActivityEstimator estimator,
	IWeatherForecast forecast,
	AccountCalendar calendar)
	: IQueryHandler<GetActivityDayQuery, ActivityDayView>
{
	#region Constants
	/// <summary>
	/// The chance of rain from which an indoor option is offered.
	/// </summary>
	private const int RainyPercent = 60;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ActivityDayView>> Handle(GetActivityDayQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ActivityDayView>();
		}

		var plans = await activity.ListPlansAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var sessions = await activity
			.ListSessionsAsync(context.AccountId, request.Date.AddDays(-Rescheduling.ReachDays), request.Date.AddDays(Rescheduling.ReachDays), cancellationToken)
			.ConfigureAwait(false);
		var pauses = await activity.ListPausesAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var steps = await activity.ListStepsAsync(context.AccountId, request.Date, cancellationToken).ConfigureAwait(false);
		var pause = pauses.FirstOrDefault(candidate => candidate.Covers(request.Date));
		var planned = pause is null ? plans.Where(plan => plan.OccursOn(request.Date)).ToList() : [];
		var count = steps.OrderBy(candidate => candidate.Source).FirstOrDefault();
		var policy = estimator.Visible();

		// Seen from a later day, occurrences still to come would count as missed.
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return new ActivityDayView(
			request.Date,
			planned.Select(ActivityPlanView.From).ToList(),
			CountedSessions.From(sessions).Where(session => session.Date == request.Date).Select(session => SessionView.From(session, policy)).ToList(),
			pause is null ? null : PauseView.From(pause),
			count is null ? null : new StepsView(count.Date, count.Steps, count.Source),
			await AdviseAsync(request.Date, planned, cancellationToken).ConfigureAwait(false),
			request.Date == today ? Rescheduling.Suggest(new ActivityWeek(plans, sessions, pauses), today) : null);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Offers indoor options for outdoor slots when it is rainy or hot.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="planned">The slots of the day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The advice, or null without a forecast.</returns>
	private async Task<WeatherAdvice?> AdviseAsync(DateOnly date, IReadOnlyList<ActivityPlan> planned, CancellationToken cancellationToken)
	{
		var outlook = await forecast.FindAsync(date, cancellationToken).ConfigureAwait(false);
		if (outlook is null)
		{
			return null;
		}

		var isBad = outlook.RainProbabilityPercent >= RainyPercent || outlook.TemperatureCelsius >= HealthPolicy.Draft.HeatThresholdCelsius;
		var indoor = planned.Where(plan => isBad && plan.IsOutdoor).Select(plan => new IndoorAdvice(plan.Id.Value, plan.IndoorAlternative)).ToList();
		return new WeatherAdvice(outlook, indoor);
	}
	#endregion
}
