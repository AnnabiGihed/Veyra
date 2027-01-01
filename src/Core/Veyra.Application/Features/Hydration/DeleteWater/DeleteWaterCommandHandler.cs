namespace Veyra.Application.Features.Hydration.DeleteWater;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Hydration;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="DeleteWaterCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="hydration">The drinks.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteWaterCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHydrationRepository hydration,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteWaterCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteWaterCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Hydration, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var entry = await hydration.FindAsync(context.AccountId, new WaterEntryId(request.Id), cancellationToken).ConfigureAwait(false);
		if (entry is null)
		{
			return Result.Failure(HydrationErrors.EntryNotFound, ResultExceptionType.NotFound);
		}

		hydration.Remove(entry);
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
