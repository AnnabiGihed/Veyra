namespace Veyra.Application.Features.Health.GetHealthProfile;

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
/// Purpose     : Handles <see cref="GetHealthProfileQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="profiles">The profiles.</param>
public sealed class GetHealthProfileQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthProfileRepository profiles)
	: IQueryHandler<GetHealthProfileQuery, HealthProfileView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<HealthProfileView>> Handle(GetHealthProfileQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<HealthProfileView>();
		}

		var profile = await profiles.FindProfileAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return profile is null
			? Result.Failure<HealthProfileView>(HealthProfileErrors.NotFound, ResultExceptionType.NotFound)
			: HealthProfileView.From(profile);
	}
	#endregion
}
