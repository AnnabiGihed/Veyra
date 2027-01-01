namespace Veyra.Application.Features.Supplements.UpdateSupplement;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="UpdateSupplementCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="supplements">The items.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class UpdateSupplementCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISupplementRepository supplements,
	IUnitOfWork unitOfWork)
	: ICommandHandler<UpdateSupplementCommand, SupplementView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SupplementView>> Handle(UpdateSupplementCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Supplements, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<SupplementView>();
		}

		var item = await supplements.FindAsync(context.AccountId, new SupplementId(request.Id), cancellationToken).ConfigureAwait(false);
		if (item is null)
		{
			return Result.Failure<SupplementView>(SupplementErrors.NotFound, ResultExceptionType.NotFound);
		}

		if (item.Version != request.ExpectedVersion)
		{
			return Result.Failure<SupplementView>(SupplementErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var updated = item.Update(request.Details);
		if (updated.IsFailure)
		{
			return updated.ForwardFailure<SupplementView>();
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<SupplementView>() : SupplementView.From(item);
	}
	#endregion
}
