namespace Veyra.Application.Features.Shopping.Trip;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SuggestTripQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="access">The lists of the account.</param>
/// <param name="trips">Suggests the trip.</param>
public sealed class SuggestTripQueryHandler(IAccountContext context, ShoppingListAccess access, ShoppingTripReader trips)
	: IQueryHandler<SuggestTripQuery, TripSuggestion>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<TripSuggestion>> Handle(SuggestTripQuery request, CancellationToken cancellationToken)
	{
		var found = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
		return found.IsFailure
			? found.ForwardFailure<TripSuggestion>()
			: await trips.SuggestAsync(context.AccountId, found.Value, cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
