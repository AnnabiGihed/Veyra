namespace Veyra.Application.Features.Pantry.DeleteItem;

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
/// Purpose     : Handles <see cref="DeletePantryItemCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="pantry">The pantry.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePantryItemCommandHandler(IAccountContext context, IFeatureGate featureGate, IPantryRepository pantry, IUnitOfWork unitOfWork)
	: ICommandHandler<DeletePantryItemCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeletePantryItemCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Pantry, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var item = await pantry.FindAsync(context.AccountId, new PantryItemId(request.Id), cancellationToken).ConfigureAwait(false);
		if (item is null)
		{
			return Result.Failure(PantryErrors.NotFound, ResultExceptionType.NotFound);
		}

		pantry.Remove(item);
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
