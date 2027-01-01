namespace Veyra.Application.Features.Shopping.CreateList;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="CreateShoppingListCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="lists">The lists.</param>
/// <param name="builder">The computation of lines.</param>
/// <param name="views">The display of lists.</param>
/// <param name="calendar">The date of the person.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateShoppingListCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IShoppingListRepository lists,
	ShoppingListBuilder builder,
	ShoppingViews views,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<CreateShoppingListCommand, ShoppingListView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingListView>> Handle(CreateShoppingListCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Shopping, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ShoppingListView>();
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (request.From < today || request.To < request.From || request.To.DayNumber - request.From.DayNumber >= ShoppingList.MaximumWindowDays)
		{
			return Result.Failure<ShoppingListView>(ShoppingErrors.WindowInvalid);
		}

		if (await lists.HasOpenAsync(context.AccountId, request.From, request.To, cancellationToken).ConfigureAwait(false))
		{
			return Result.Failure<ShoppingListView>(ShoppingErrors.ListExists, ResultExceptionType.Conflict);
		}

		var (mark, drafts) = await builder.BuildAsync(context.AccountId, request.From, request.To, today, [], cancellationToken).ConfigureAwait(false);
		var created = ShoppingList.Create(context.AccountId, request.From, request.To, mark, drafts, clock.GetUtcNow());
		if (created.IsFailure)
		{
			return created.ForwardFailure<ShoppingListView>();
		}

		lists.Add(created.Value);
		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess
			? await views.ComposeAsync(created.Value, context.AccountId, cancellationToken).ConfigureAwait(false)
			: stored.ForwardFailure<ShoppingListView>();
	}
	#endregion
}
