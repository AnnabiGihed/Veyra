namespace Veyra.Application.Features.Health.PreviewGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="PreviewGuidanceQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
/// <param name="reader">The stored inputs.</param>
/// <param name="guidance">The guidance.</param>
/// <param name="calendar">The local date.</param>
public sealed class PreviewGuidanceQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthPolicyGate policyGate,
	HealthReader reader,
	IGuidanceRepository guidance,
	AccountCalendar calendar)
	: IQueryHandler<PreviewGuidanceQuery, GuidancePreview>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<GuidancePreview>> Handle(PreviewGuidanceQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.ProfessionalGuidance, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<GuidancePreview>();
		}

		// The effect is computed from profile data, so that feature must be on too.
		var profileGate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (profileGate.IsFailure)
		{
			return profileGate.ForwardFailure<GuidancePreview>();
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<GuidancePreview>();
		}

		var records = await guidance.ListAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var record = records.FirstOrDefault(candidate => candidate.Id.Value == request.Id);
		if (record is null)
		{
			return Result.Failure<GuidancePreview>(GuidanceErrors.NotFound, ResultExceptionType.NotFound);
		}

		var inputs = await reader.ReadAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<GuidancePreview>();
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var current = inputs.Value.ToRequest(today);
		var limits = HealthReader.LimitsOf(records.Where(other => other.Id != record.Id)).Combine(record.Latest.ToContent().Limits);
		var bounds = GuidanceBounds.Check(limits, inputs.Value.Profile.FormulaReference, inputs.Value.Latest.WeightKg, policy.Value.Policy);
		return new GuidancePreview(
			bounds.IsSuccess,
			NutritionTargetCalculator.Calculate(current, policy.Value.Policy, policy.Value.IsReviewed),
			bounds.IsSuccess ? NutritionTargetCalculator.Calculate(current with { Limits = limits }, policy.Value.Policy, policy.Value.IsReviewed) : null);
	}
	#endregion
}
