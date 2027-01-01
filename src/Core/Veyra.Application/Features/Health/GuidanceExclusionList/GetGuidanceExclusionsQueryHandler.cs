namespace Veyra.Application.Features.Health.GuidanceExclusionList;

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
/// Purpose     : Gives the guidance vocabulary to a person who may record guidance.
/// </summary>
/// <param name="context">Who is asking.</param>
/// <param name="featureGate">Refuses the request while the feature is off.</param>
public sealed class GetGuidanceExclusionsQueryHandler(IAccountContext context, IFeatureGate featureGate)
	: IQueryHandler<GetGuidanceExclusionsQuery, IReadOnlyList<GuidanceExclusionEntry>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<GuidanceExclusionEntry>>> Handle(GetGuidanceExclusionsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.ProfessionalGuidance, cancellationToken).ConfigureAwait(false);
		return gate.IsFailure
			? gate.ForwardFailure<IReadOnlyList<GuidanceExclusionEntry>>()
			: Result.Success(GuidanceVocabulary.Entries);
	}
	#endregion
}
