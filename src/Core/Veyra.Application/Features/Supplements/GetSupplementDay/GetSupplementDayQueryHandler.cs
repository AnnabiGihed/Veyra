namespace Veyra.Application.Features.Supplements.GetSupplementDay;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetSupplementDayQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="supplements">The items and doses.</param>
public sealed class GetSupplementDayQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISupplementRepository supplements)
	: IQueryHandler<GetSupplementDayQuery, IReadOnlyList<PlannedDoseView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<PlannedDoseView>>> Handle(GetSupplementDayQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Supplements, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<PlannedDoseView>>();
		}

		var items = await supplements.ListAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var doses = await supplements.ListDosesAsync(context.AccountId, request.Date, cancellationToken).ConfigureAwait(false);
		return items.Where(item => item.IsPlannedOn(request.Date))
			.SelectMany(item => item.Times.Select(slot => new PlannedDoseView(
				item.Id.Value,
				item.Name,
				item.Kind,
				item.DoseText,
				slot,
				doses.FirstOrDefault(dose => dose.SupplementId == item.Id && dose.Slot == slot)?.Status)))
			.OrderBy(dose => dose.Slot)
			.ToList();
	}
	#endregion
}
