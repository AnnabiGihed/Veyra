namespace Veyra.Application.Features.Sleep.GetSleepProfile;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetSleepProfileQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="profiles">The sleep profiles.</param>
public sealed class GetSleepProfileQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISleepProfileRepository profiles)
	: IQueryHandler<GetSleepProfileQuery, SleepProfileView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SleepProfileView>> Handle(GetSleepProfileQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<SleepProfileView>(gate.Error, gate.ResultExceptionType);
		}

		var profile = await profiles.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return profile is null
			? Result.Failure<SleepProfileView>(SleepProfileErrors.NotFound, ResultExceptionType.NotFound)
			: SleepProfileView.From(profile);
	}
	#endregion
}
