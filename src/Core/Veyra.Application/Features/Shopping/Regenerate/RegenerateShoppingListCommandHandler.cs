namespace Veyra.Application.Features.Shopping.Regenerate;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="RegenerateShoppingListCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="access">The lists of the account.</param>
/// <param name="builder">The computation of lines.</param>
/// <param name="safety">The dietary rules of the person.</param>
/// <param name="views">The display of lists.</param>
/// <param name="calendar">Tells the local date of the account.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegenerateShoppingListCommandHandler(
	IAccountContext context,
	ShoppingListAccess access,
	ShoppingListBuilder builder,
	ShoppingSafety safety,
	ShoppingViews views,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<RegenerateShoppingListCommand, ShoppingListView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingListView>> Handle(RegenerateShoppingListCommand request, CancellationToken cancellationToken)
	{
		var found = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
		if (found.IsFailure)
		{
			return found.ForwardFailure<ShoppingListView>();
		}

		var list = found.Value;
		var current = list.Expect(request.ExpectedVersion);
		if (current.IsFailure)
		{
			return current.ForwardFailure<ShoppingListView>();
		}

		// Meals of days that are over need no shopping anymore.
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var running = list.EnsureNotOver(today);
		if (running.IsFailure)
		{
			return running.ForwardFailure<ShoppingListView>();
		}

		var refused = await safety.RefusedAsync(list, cancellationToken).ConfigureAwait(false);
		var zone = await calendar.GetZoneAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var purchases = list.Purchases(refused, zone);
		var madeOn = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(list.CreatedAtUtc, zone).DateTime);
		var (mark, drafts) = await builder.BuildAsync(context.AccountId, list.From, list.To, madeOn, purchases, cancellationToken).ConfigureAwait(false);
		var regenerated = list.Regenerate(drafts, mark, refused);
		if (regenerated.IsFailure)
		{
			return regenerated.ForwardFailure<ShoppingListView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess
			? await views.ComposeAsync(list, context.AccountId, cancellationToken).ConfigureAwait(false)
			: stored.ForwardFailure<ShoppingListView>();
	}
	#endregion
}
