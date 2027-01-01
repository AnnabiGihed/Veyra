namespace Veyra.Application.Features.Scheduling.ListDayOverrides;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListDayOverridesQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="overrides">The overrides.</param>
public sealed class ListDayOverridesQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IDayOverrideRepository overrides)
	: IQueryHandler<ListDayOverridesQuery, IReadOnlyList<DayOverrideView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<DayOverrideView>>> Handle(ListDayOverridesQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<IReadOnlyList<DayOverrideView>>(gate.Error, gate.ResultExceptionType);
		}

		var found = await overrides.ListAsync(context.AccountId, request.From, request.To, cancellationToken).ConfigureAwait(false);
		return Result.Success<IReadOnlyList<DayOverrideView>>([.. found.Select(DayOverrideView.From)]);
	}
	#endregion
}
