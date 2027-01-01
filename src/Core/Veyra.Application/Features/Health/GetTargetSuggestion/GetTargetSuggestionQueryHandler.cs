namespace Veyra.Application.Features.Health.GetTargetSuggestion;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetTargetSuggestionQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
/// <param name="reader">The stored inputs.</param>
/// <param name="calendar">The local date.</param>
public sealed class GetTargetSuggestionQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthPolicyGate policyGate,
	HealthReader reader,
	AccountCalendar calendar)
	: IQueryHandler<GetTargetSuggestionQuery, TargetSuggestionView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<TargetSuggestionView>> Handle(GetTargetSuggestionQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<TargetSuggestionView>();
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<TargetSuggestionView>();
		}

		var inputs = await reader.ReadAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<TargetSuggestionView>();
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var (candidate, isAdapted) = await reader.CalculateAsync(context.AccountId, inputs.Value, policy.Value, today, cancellationToken).ConfigureAwait(false);
		return new TargetSuggestionView(isAdapted ? candidate : null);
	}
	#endregion
}
