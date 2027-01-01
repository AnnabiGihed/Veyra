namespace Veyra.Application.Features.Hydration.GetHydrationSettings;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Hydration;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetHydrationSettingsQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="hydration">The settings.</param>
public sealed class GetHydrationSettingsQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHydrationRepository hydration)
	: IQueryHandler<GetHydrationSettingsQuery, HydrationSettingsView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<HydrationSettingsView>> Handle(GetHydrationSettingsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Hydration, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<HydrationSettingsView>();
		}

		var settings = await hydration.FindSettingsAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return new HydrationSettingsView(settings?.ToDetails() ?? HydrationDetails.Default, settings?.Version ?? 0);
	}
	#endregion
}
