namespace Veyra.Application.Features.Supplements.ArchiveSupplement;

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
/// Purpose     : Handles <see cref="ArchiveSupplementCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="supplements">The items.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class ArchiveSupplementCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISupplementRepository supplements,
	IUnitOfWork unitOfWork)
	: ICommandHandler<ArchiveSupplementCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(ArchiveSupplementCommand request, CancellationToken cancellationToken)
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

		item.Archive();
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
