namespace Veyra.Application.Features.Sleep.DeleteSleepLog;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="DeleteSleepLogCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="logs">The logged nights.</param>
/// <param name="deletedImports">Keeps a deleted import from coming back.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteSleepLogCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISleepLogRepository logs,
	DeletedImports deletedImports,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteSleepLogCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteSleepLogCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure(gate.Error, gate.ResultExceptionType);
		}

		var log = await logs.FindAsync(context.AccountId, new SleepLogId(request.Id), cancellationToken).ConfigureAwait(false);
		if (log is null)
		{
			return Result.Failure(SleepLogErrors.NotFound, ResultExceptionType.NotFound);
		}

		logs.Remove(log);
		if (log.Source == SleepSource.HealthConnect)
		{
			deletedImports.Remember(context.AccountId, ImportedRecordKind.Sleep, log.SourceId);
		}

		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
