namespace Veyra.Application.Features.Health.ApplyGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ApplyGuidanceCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
/// <param name="reader">The stored inputs.</param>
/// <param name="guidance">The guidance.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class ApplyGuidanceCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthPolicyGate policyGate,
	HealthReader reader,
	IGuidanceRepository guidance,
	IUnitOfWork unitOfWork)
	: ICommandHandler<ApplyGuidanceCommand, GuidanceView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<GuidanceView>> Handle(ApplyGuidanceCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.ProfessionalGuidance, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<GuidanceView>();
		}

		// The effect is computed from profile data, so that feature must be on too.
		var profileGate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (profileGate.IsFailure)
		{
			return profileGate.ForwardFailure<GuidanceView>();
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<GuidanceView>();
		}

		var records = await guidance.ListAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var record = records.FirstOrDefault(candidate => candidate.Id.Value == request.Id);
		if (record is null)
		{
			return Result.Failure<GuidanceView>(GuidanceErrors.NotFound, ResultExceptionType.NotFound);
		}

		var inputs = await reader.ReadAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<GuidanceView>();
		}

		var limits = HealthReader.LimitsOf(records.Where(other => other.Id != record.Id)).Combine(record.Latest.ToContent().Limits);
		var bounds = GuidanceBounds.Check(limits, inputs.Value.Profile.FormulaReference, inputs.Value.Latest.WeightKg, policy.Value.Policy);
		if (bounds.IsFailure)
		{
			return bounds.ForwardFailure<GuidanceView>();
		}

		var applied = record.Apply();
		if (applied.IsFailure)
		{
			return applied.ForwardFailure<GuidanceView>();
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<GuidanceView>() : GuidanceView.From(record);
	}
	#endregion
}
