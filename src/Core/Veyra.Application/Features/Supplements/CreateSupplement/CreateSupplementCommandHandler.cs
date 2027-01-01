namespace Veyra.Application.Features.Supplements.CreateSupplement;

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
/// Purpose     : Handles <see cref="CreateSupplementCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="supplements">The items.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class CreateSupplementCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISupplementRepository supplements,
	IUnitOfWork unitOfWork)
	: ICommandHandler<CreateSupplementCommand, SupplementView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SupplementView>> Handle(CreateSupplementCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Supplements, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<SupplementView>();
		}

		var created = Supplement.Create(context.AccountId, request.Details);
		if (created.IsFailure)
		{
			return created.ForwardFailure<SupplementView>();
		}

		supplements.Add(created.Value);
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<SupplementView>() : SupplementView.From(created.Value);
	}
	#endregion
}
