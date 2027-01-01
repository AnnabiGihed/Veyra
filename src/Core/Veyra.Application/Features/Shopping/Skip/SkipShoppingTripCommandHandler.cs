namespace Veyra.Application.Features.Shopping.Skip;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SkipShoppingTripCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="access">The lists of the account.</param>
/// <param name="proposer">The fallback meals.</param>
/// <param name="views">The display of lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SkipShoppingTripCommandHandler(
	IAccountContext context,
	ShoppingListAccess access,
	FallbackProposer proposer,
	ShoppingViews views,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<SkipShoppingTripCommand, SkippedTripView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SkippedTripView>> Handle(SkipShoppingTripCommand request, CancellationToken cancellationToken)
	{
		var found = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
		if (found.IsFailure)
		{
			return found.ForwardFailure<SkippedTripView>();
		}

		var list = found.Value;
		var current = list.Expect(request.ExpectedVersion);
		var skipped = current.IsFailure ? current : list.Skip(clock.GetUtcNow());
		if (skipped.IsFailure)
		{
			return skipped.ForwardFailure<SkippedTripView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		if (stored.IsFailure)
		{
			return stored.ForwardFailure<SkippedTripView>();
		}

		var meals = await proposer.ProposeAsync(context.AccountId, list, cancellationToken).ConfigureAwait(false);
		return new SkippedTripView(await views.ComposeAsync(list, context.AccountId, cancellationToken).ConfigureAwait(false), meals);
	}
	#endregion
}
