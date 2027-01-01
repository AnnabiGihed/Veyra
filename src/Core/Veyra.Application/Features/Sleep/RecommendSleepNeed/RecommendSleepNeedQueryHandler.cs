namespace Veyra.Application.Features.Sleep.RecommendSleepNeed;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Handles <see cref="RecommendSleepNeedQuery"/>. The date of birth is read only while the health profile is on.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="calendar">Tells the date where the person lives.</param>
/// <param name="health">The health profile with the date of birth.</param>
/// <param name="profiles">The sleep profile with the work week.</param>
/// <param name="logs">The logged nights.</param>
public sealed class RecommendSleepNeedQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	AccountCalendar calendar,
	IHealthProfileRepository health,
	ISleepProfileRepository profiles,
	ISleepLogRepository logs)
	: IQueryHandler<RecommendSleepNeedQuery, SleepAdvice>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SleepAdvice>> Handle(RecommendSleepNeedQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<SleepAdvice>(gate.Error, gate.ResultExceptionType);
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var birthDate = await FindBirthDateAsync(cancellationToken).ConfigureAwait(false);
		var ageGroup = birthDate is { } date ? SleepNeedGuide.FindAgeGroup(HealthMeasures.Age(date, today)) : request.AgeGroup;
		if (ageGroup is not { } group)
		{
			return new SleepAdvice(birthDate is null ? SleepAdviceOutcome.AgeNeeded : SleepAdviceOutcome.NotCovered, null);
		}

		var profile = await profiles.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var nights = await logs.ListAsync(context.AccountId, today.AddDays(1 - SleepNeedGuide.HistoryDays), today, cancellationToken).ConfigureAwait(false);
		return new SleepAdvice(SleepAdviceOutcome.Recommended, SleepNeedGuide.Recommend(group, profile?.ToSettings(), nights));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the date of birth, which belongs to the health profile and counts only while the person has that switched on.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The date, or <see langword="null"/>.</returns>
	private async Task<DateOnly?> FindBirthDateAsync(CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		return gate.IsFailure ? null : (await health.FindProfileAsync(context.AccountId, cancellationToken).ConfigureAwait(false))?.BirthDate;
	}
	#endregion
}
