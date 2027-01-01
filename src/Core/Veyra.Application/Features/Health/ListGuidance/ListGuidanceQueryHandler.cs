namespace Veyra.Application.Features.Health.ListGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListGuidanceQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="guidance">The guidance.</param>
public sealed class ListGuidanceQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IGuidanceRepository guidance)
	: IQueryHandler<ListGuidanceQuery, IReadOnlyList<GuidanceView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<GuidanceView>>> Handle(ListGuidanceQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.ProfessionalGuidance, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<GuidanceView>>();
		}

		var records = await guidance.ListAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return records.Select(GuidanceView.From).ToList();
	}
	#endregion
}
