namespace Veyra.Application.Features.Scheduling.DeleteDayOverride;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="DeleteDayOverrideCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="overrides">The overrides.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteDayOverrideCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IDayOverrideRepository overrides,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteDayOverrideCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteDayOverrideCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure(gate.Error, gate.ResultExceptionType);
		}

		var existing = await overrides.FindAsync(context.AccountId, request.Date, cancellationToken).ConfigureAwait(false);
		if (existing is null)
		{
			return Result.Failure(ScheduleErrors.OverrideNotFound, ResultExceptionType.NotFound);
		}

		overrides.Remove(existing);
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
