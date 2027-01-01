namespace Veyra.Application.Features.Health.ListWeights;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListWeightsQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="weights">The weights.</param>
public sealed class ListWeightsQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IWeightRepository weights)
	: IQueryHandler<ListWeightsQuery, IReadOnlyList<WeightView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<WeightView>>> Handle(ListWeightsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<WeightView>>();
		}

		var entries = await weights.ListAsync(context.AccountId, request.From, request.To, cancellationToken).ConfigureAwait(false);
		return entries.Select(WeightView.From).ToList();
	}
	#endregion
}
