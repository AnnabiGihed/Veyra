namespace Veyra.Application.Features.Pantry.AdjustItem;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="AdjustPantryItemCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="pantry">The pantry.</param>
/// <param name="views">The naming of items.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class AdjustPantryItemCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IPantryRepository pantry,
	PantryViews views,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<AdjustPantryItemCommand, PantryItemView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PantryItemView>> Handle(AdjustPantryItemCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Pantry, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<PantryItemView>();
		}

		var item = await pantry.FindAsync(context.AccountId, new PantryItemId(request.Id), cancellationToken).ConfigureAwait(false);
		if (item is null)
		{
			return Result.Failure<PantryItemView>(PantryErrors.NotFound, ResultExceptionType.NotFound);
		}

		var adjusted = item.Adjust(request.Delta, request.Reason, clock.GetUtcNow());
		if (adjusted.IsFailure)
		{
			return adjusted.ForwardFailure<PantryItemView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		if (stored.IsFailure)
		{
			return stored.ForwardFailure<PantryItemView>();
		}

		var shown = await views.ComposeAsync(context.AccountId, [item], cancellationToken).ConfigureAwait(false);
		return shown[0];
	}
	#endregion
}
