namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="RetryImportCommand"/>.
/// </summary>
/// <param name="runs">The history of imports.</param>
/// <param name="audit">The record of staff changes.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class RetryImportCommandHandler(IImportRunRepository runs, IAuditTrail audit, IUnitOfWork unitOfWork, TimeProvider clock)
	: ICommandHandler<RetryImportCommand, ImportRunView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ImportRunView>> Handle(RetryImportCommand request, CancellationToken cancellationToken)
	{
		var run = await runs.FindAsync(new ImportRunId(request.RunId), cancellationToken).ConfigureAwait(false);
		if (run is null)
		{
			return Result.Failure<ImportRunView>(RetailErrors.RunNotFound, ResultExceptionType.NotFound);
		}

		if (run.State != ImportState.Failed)
		{
			return Result.Failure<ImportRunView>(RetailErrors.RunNotFailed, ResultExceptionType.Conflict);
		}

		audit.Record("retail.import.retry", nameof(ImportRun), run.Id.Value);

		// The jobs host runs the import; asking twice before it did answers with the same waiting run.
		var pending = await runs.ListByStateAsync(ImportState.Pending, cancellationToken).ConfigureAwait(false);
		var queued = pending.FirstOrDefault(waiting => string.Equals(waiting.Source, run.Source, StringComparison.Ordinal)
			&& string.Equals(waiting.Partition, run.Partition, StringComparison.Ordinal));
		if (queued is null)
		{
			var attempt = await runs.CountFailuresSinceSuccessAsync(run.Source, cancellationToken).ConfigureAwait(false) + 1;
			queued = ImportRun.Queue(run.Source, run.Partition, attempt, clock.GetUtcNow());
			runs.Add(queued);
		}

		var recorded = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return recorded.IsSuccess ? ImportRunView.From(queued) : recorded.ForwardFailure<ImportRunView>();
	}
	#endregion
}
