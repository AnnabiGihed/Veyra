namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="RemoveShoppingLineCommand"/>.
/// </summary>
/// <param name="access">The lists of the account.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveShoppingLineCommandHandler(ShoppingListAccess access, IUnitOfWork unitOfWork) : ICommandHandler<RemoveShoppingLineCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(RemoveShoppingLineCommand request, CancellationToken cancellationToken)
	{
		var found = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
		if (found.IsFailure)
		{
			return found.ForwardFailure();
		}

		var removed = found.Value.RemoveLine(request.StableId);
		return removed.IsFailure ? removed : await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
