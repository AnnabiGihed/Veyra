namespace Veyra.Application.Features.Supplements.MarkDose;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="MarkDoseCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="supplements">The items and doses.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class MarkDoseCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISupplementRepository supplements,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<MarkDoseCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(MarkDoseCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Supplements, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var item = await supplements.FindAsync(context.AccountId, new SupplementId(request.Id), cancellationToken).ConfigureAwait(false);
		if (item is null)
		{
			return Result.Failure(SupplementErrors.NotFound, ResultExceptionType.NotFound);
		}

		if (!item.IsPlanned(request.Date, request.Slot))
		{
			return Result.Failure(SupplementErrors.DoseNotPlanned, ResultExceptionType.NotFound);
		}

		var doses = await supplements.ListDosesAsync(context.AccountId, request.Date, cancellationToken).ConfigureAwait(false);
		var dose = doses.FirstOrDefault(candidate => candidate.SupplementId == item.Id && candidate.Slot == request.Slot);
		if (dose is null)
		{
			dose = SupplementDose.Create(item, request.Date, request.Slot);
			supplements.Add(dose);
		}

		dose.Mark(request.Status, clock.GetUtcNow());
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
