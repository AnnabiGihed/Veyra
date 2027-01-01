namespace Veyra.Application.Features.Health.GetBmi;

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
/// Purpose     : Handles <see cref="GetBmiQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
/// <param name="reader">The stored inputs.</param>
public sealed class GetBmiQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthPolicyGate policyGate,
	HealthReader reader)
	: IQueryHandler<GetBmiQuery, BmiView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<BmiView>> Handle(GetBmiQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<BmiView>();
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<BmiView>();
		}

		var inputs = await reader.ReadAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<BmiView>();
		}

		var bmi = HealthMeasures.Bmi(inputs.Value.Latest.WeightKg, inputs.Value.Profile.HeightCm);
		return new BmiView(bmi, HealthMeasures.ClassOf(bmi, policy.Value.Policy), policy.Value.Policy.Version, policy.Value.IsReviewed);
	}
	#endregion
}
